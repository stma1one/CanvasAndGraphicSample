# משימה יישומית 1: בניית סצנה גאומטרית אינטראקטיבית על `GraphicsView`

> [!IMPORTANT]
> **Branch בסיס למשימה:** `01-architecture-and-basic-shapes`
>
> **מטרת המשימה:** ליישם מסך עצמאי חדש בתוך האפליקציה המצייר סצנה דו-ממדית (2D) מבוססת צורות בסיסיות, תוך שמירה מלאה על ארכיטקטורת **Vanilla C# MVVM**, **DI Extensions** ו-**Shell Flyout**.

---

## 1. תיאור המשימה

בחרו **אחת** משלוש הסצנות הבאות (או הציעו רעיון דומה למורה) ובנו לה מסך שלם חדש ב-`Flyout`:

| אפשרות | מה מציירים על ה-Canvas? | אינטראקציה נדרשת מה-ViewModel |
| :--- | :--- | :--- |
| **א. בית עם גינה ושמש/ירח** | קיר מלבני, גג משולש (`PathF`), דלת, חלון, דשא ושמש/ירח (`FillCircle`). | מתג מעבר בין מצב **"יום"** למצב **"לילה"** (משנה שמיים, שמש לירח ומדליק אור בחלון). |
| **ב. רמזור חכם** | גוף רמזור מעוגל (`FillRoundedRectangle`), עמוד תמיכה ושלושה עיגולים (`FillEllipse`). | כפתור **"החלף מצב רמזור"** (`אדום -> אדום-צהוב -> ירוק -> צהוב`) + כפתור איפוס עם `CanExecute`. |
| **ג. רובוט דו-ממדי** | ראש, עיניים, אנטנה (`DrawLine`), גוף, ידיים ורגליים בעזרת צורות בסיסיות. | כפתורי שליטה בצבע הרובוט ובמצב הרוח שלו (**שמח / מופתע** — משנה את צורת הפה ב-`PathF`). |

---

## 2. דרישות טכניות מחייבות

1. **יצירת מודל (Model):** צרו `record` חדש תחת `Models/` המייצג את מצב הסצנה או ערכת הצבעים שלה.
2. **שירות ו-DI Extensions:**
   - צרו ממשק ושירות חדש תחת `Services/` (למשל `ITrafficLightService` או `ISceneThemeService`).
   - רשמו את השירות, ה-ViewModel והדף החדש בתוך `Extensions/MauiBuilderExtensions.cs` (`RegisterServices`, `RegisterViewModels`, `RegisterViews`).
3. **Vanilla C# MVVM:**
   - ה-ViewModel יורש מ-`BaseViewModel` ומממש תכונות עם `OnPropertyChanged()` מפורש (ללא `[ObservableProperty]` או `[RelayCommand]`).
   - לפחות פקודה אחת עם `CanExecute` אמיתי (למשל כפתור איפוס שננעל כשאין שינוי).
   - שימוש באירוע `RedrawRequested` כך שה-ViewModel לא יחזיק הפניה ל-`GraphicsView`.
4. **ציור על `ICanvas` (`Controls/`):**
   - מחלקת `IDrawable` ייעודית המשתמשת לפחות ב-4 פעולות ציור שונות (`FillRoundedRectangle`, `FillEllipse`/`FillCircle`, `PathF`, `DrawLine`, `DrawString`).
   - חישוב קואורדינטות **יחסי** ל-`dirtyRect.Width` ו-`dirtyRect.Height` (ללא מספרים קשיחים שייחתכו במסכים קטנים).
5. **תצוגה ו-RTL (`Views/` ו-`AppShell.xaml`):**
   - הדף מוגדר `FlowDirection="RightToLeft"` עם `x:DataType`, ופקד ה-`GraphicsView` מוגדר `FlowDirection="LeftToRight"`.
   - הוסיפו פריט `<FlyoutItem>` חדש ב-`AppShell.xaml` המנווט למסך שבניתם.
6. **בדיקות יחידה (`CanvasAndGraphicSample.Tests`):**
   - כתבו לפחות **2 בדיקות `xunit.v3`** עבור ה-ViewModel או ה-Service החדש (למשל בדיקת מעבר מצבים ובדיקת `CanExecute`).

---

## 3. שאלות הבנה להגשה / בדיקה עצמית

ענו בקצרה במחברת או בתיעוד הפרויקט:
1. מדוע הוספנו `FlowDirection="LeftToRight"` על ה-`GraphicsView` למרות שהאפליקציה כולה בעברית?
2. מה יקרה אם נשנה תכונה ב-ViewModel אך נשכח לקרוא ל-`GraphicsView.Invalidate()`?
3. מדוע רשמנו את השירות כ-`AddSingleton` ואת הדף כ-`AddTransient`?

---

## 4. אתגר בונוס (למתקדמים)

הוסיפו **Slider** (או כפתורי `+` / `-`) השולט בקנה המידה (`Scale` בין `0.6` ל-`1.3`) של הסצנה על ה-Canvas באמצעות `canvas.Scale(scale, scale)` סביב מרכז המסך, וכתבו בדיקת יחידה שמוודאת שה-Scale תמיד תחום בטווח המותר.
