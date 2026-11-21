# משימה יישומית 2: לוח ציור חכם ואישור חתימה עם מדגיש ומחק

> [!IMPORTANT]
> **Branch בסיס למשימה:** `02-touch-drawing-and-signature`
>
> **מטרת המשימה:** להרחיב או לבנות מסך ציור חופשי / חתימה דיגיטלית מבוסס מגע (`StartInteraction` / `DragInteraction` / `EndInteraction`), כולל כלים נוספים ואימות לוגי הניתן לבדיקה ב-`xunit.v3`.

---

## 1. תיאור המשימה

בנו מסך חדש (או הרחיבו עותק של מסך החתימה במסך נפרד תחת `FlyoutItem` חדש) — **"לוח חתימה ואישור חוזה"** — הכולל את היכולות הבאות:

1. **שני מצבי כלי עבודה (`ToolMode`):**
   - **עט רגיל (`Pen`):** קו אטום בעובי `2..10px`.
   - **מדגיש (`Highlighter`):** צבע שקוף למחצה (`Color.WithAlpha(0.35f)`) ועובי רחב יותר (`14px`) המאפשר להדגיש מעל ציור קיים בלי להסתיר אותו!
   - **מחק (`Eraser`):** מצייר בצבע הרקע (`Colors.White`) בעובי `16px`.
2. **כפתור "הצג מלבן תוחם" (`ShowBoundingBox`):**
   - כאשר המתג פעיל, ה-`IDrawable` קורא ל-`CalculateBoundingBox` ומצייר מסביב לחתימה מסגרת מקווקוות בצבע כתום עם מידות החתימה (`Width x Height`).
3. **כלל אימות מותאם אישית:**
   - כפתור **"אשר ושלח טופס"** (`ApproveCommand`) יהיה פעיל (`CanExecute`) **רק אם**:
     - יש תיבת סימון (`CheckBox`) "אני מאשר את התנאים" מסומנת (`IsTermsAccepted == true`), **וגם**
     - החתימה עברה בהצלחה את `ValidateSignature` (`IsValid == true`).

---

## 2. דרישות טכניות מחייבות

| תחום | דרישה |
| :--- | :--- |
| **Model** | הוסיפו תכונה `bool IsHighlighter` (או `enum DrawingTool`) ל-`DrawingStroke`. |
| **DI Extensions** | רשמו כל Service, ViewModel ו-View חדש ב-`Extensions/MauiBuilderExtensions.cs`. |
| **Vanilla C# MVVM** | שימוש מפורש ב-`OnPropertyChanged()` וב-`Command.ChangeCanExecute()` — ללא `IsEnabled` ב-XAML. |
| **GraphicsView** | שמרו על `FlowDirection="LeftToRight"` על ה-`GraphicsView` כדי שנקודות המגע יתאימו בדיוק לציור. |
| **בדיקות יחידה** | כתבו לפחות **3 בדיקות `xunit.v3`** עבור `ApproveCommand.CanExecute` (ללא אישור תנאים, חתימה קצרה מדי, והכל תקין) ועבור חישוב `CalculateBoundingBox`. |

---

## 3. שאלות הבנה להגשה

1. מדוע `DrawingStroke` שומר את `StrokeColor` ו-`StrokeSize` בתוכו במקום לקחת אותם מה-ViewModel בזמן ה-`Draw`?
2. מה היתרון בסינון נקודות קרובות מדי ב-`TryAddPoint`? מה עלול לקרות ללא הסינון במסך טלפון עם קצב דגימה גבוה (120Hz)?
3. מדוע כתבנו `FakeSignatureService` בבדיקות היחידה במקום לשמור קבצים אמיתיים לדיסק בזמן הרצת `dotnet test`?

---

## 4. אתגר בונוס (למתקדמים)

הוסיפו פקודת **Redo** (ביטול של Undo) באמצעות מחסנית `Stack<DrawingStroke> _redoStack` ב-ViewModel:
- לחיצה על `Undo` מעבירה את המשיכה האחרונה ל-`_redoStack`.
- לחיצה על `Redo` מחזירה אותה ל-`_strokes`.
- ציור משיכה חדשה מנקה את `_redoStack`.
- כתבו בדיקת יחידה שמוודאת ש-`RedoCommand.CanExecute` מתעדכן בהתאם!
