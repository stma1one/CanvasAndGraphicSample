# מבנה וארכיטקטורת הפרויקט — סדנת Canvas וגרפיקה 2D ב-.NET MAUI

> [!NOTE]
> **מטרת מסמך זה:** לתת לתלמידי הנדסת תוכנה (כיתה י"א) תמונת על מלאה וברורה של **ארכיטקטורת הפרויקט**, השכבות השונות, תרשים זרימת המסכים (`Screen-Flow`), תרשים המחלקות (`UML`), הזרקת התלויות (`DI Extensions`), ומבנה ענפי ה-Git (`Branches`) של הסדנה.

---

## 1. תרשים ארכיטקטורה כללית ושכבות (MVVM + Canvas)

הפרויקט בנוי לפי עקרונות **Vanilla C# MVVM** (מימוש מפורש של `INotifyPropertyChanged` ו-`ICommand.CanExecute` ללא Source Generators) בשילוב מנוע הגרפיקה הדו-ממדי המובנה `Microsoft.Maui.Graphics`:

![תרשים ארכיטקטורה כללית של השכבות בפרויקט](../Images/Architecture-Overview.png)

### חלוקת האחריות בין התיקיות (Layers)

| תיקייה / שכבה | מה נמצא בה? | כלל ברזל ארכיטקטוני |
| :--- | :--- | :--- |
| **`Models/`** | מודלי נתונים נקיים (`CanvasThemePalette`, `DrawingStroke`, `SignatureValidationResult`, `FallingItem`, `BarChartEntry`, `GridMoveResult`). | ללא תלות ב-UI, ללא פקודות וללא קוד XAML. העדפה ל-`record` לנתונים בלתי-משתנים. |
| **`Services/`** | שירותים ומנועי לוגיקה טהורה (`IShapePaletteService`, `ISignatureService`, `IGameEngineService`, `IGridGameService`). | כל חישוב גאומטרי, אימות, ייצוא SVG, התנגשויות ומיפוי תאים יושב כאן — **100% ניתן לבדיקה ב-`xunit.v3`**. |
| **`ViewModels/`** | `BaseViewModel` ו-ViewModel לכל מסך (`BasicShapesViewModel`, `SignatureViewModel`, `GameViewModel`, `GridAndChartsViewModel`). | מקבלים שירותים דרך **Constructor DI**, חושפים `ICommand` עם `CanExecute`, ומרימים אירוע `RedrawRequested` במקום להחזיק הפניה ל-`GraphicsView`. |
| **`Controls/`** | מחלקות ציור (`IDrawable`): `BasicShapesDrawable`, `SignatureDrawable`, `GameCanvasDrawable`, `GridBoardDrawable`, `StatsBarChartDrawable`. | אחראיות **רק על הציור** ב-`Draw(ICanvas, RectF)` לפי המצב שב-ViewModel. |
| **`Views/`** | מסכי ה-XAML + Code-Behind (`BasicShapesPage`, `SignaturePage`, `GamePage`, `GridAndChartsPage`). | `FlowDirection="RightToLeft"` על הדף, **`FlowDirection="LeftToRight"` על כל `<GraphicsView>`**, ו-`x:DataType` (Compiled Bindings). |
| **`Extensions/`** | `MauiBuilderExtensions.cs` (`RegisterServices`, `RegisterViewModels`, `RegisterViews`). | רישום מודולרי ונקי במיכל ה-DI מתוך `MauiProgram.cs`. |
| **`CanvasAndGraphicSample.Tests/`** | פרויקט בדיקות `xunit.v3` (`BasicShapesTests`, `SignatureTests`, `GameEngineTests`, `GridAndChartsTests`). | רץ ישירות על `net10.0` ללא אמולטור (`32` בדיקות עוברות). |

---

## 2. תרשים זרימת מסכים (Shell Flyout Navigation)

הניווט בין ארבעת השלבים מתבצע דרך תפריט צד (`FlyoutBehavior="Flyout"`) בעברית (`FlowDirection="RightToLeft"`) המוגדר ב-`AppShell.xaml`:

![תרשים זרימת המסכים והניווט באפליקציה](../Images/Screen-Flow.png)

---

## 3. תרשים מחלקות (UML Class Diagram)

תרשים זה ממפה את המחלקות והקשרים בפרויקט בשני לוחות מסודרים (כדי שאף מחלקה לא תיחתך בין עמודים):

![תרשים מחלקות UML (חלק א') — Models ו-Services](../Images/Architecture-UML.png)

![תרשים מחלקות UML (חלק ב') — ViewModels, Drawables, Views וקשרי DI](../Images/Architecture-UML-UI.png)

---

## 4. איך לעבוד עם ענפי ה-Git (`Branches`) והמסמכים?

- **ענף `main` (סביבת העבודה של התלמיד):** מכיל פרויקט MAUI נקי יחד עם כל המדריכים ב-PDF (`CanvasAndGraphicSample/Docs/`), כל המשימות ב-PDF (`CanvasAndGraphicSample/Docs/Assignments/`), וכל קבצי המקור ב-Markdown ותרשימי הארכיטקטורה (`Learning/`).
- **ענפי הדוגמה המצטברים (לצפייה והשוואה):**
  1. `01-architecture-and-basic-shapes` — תשתית MVVM, DI Extensions, Flyout וצורות 2D בסיסיות.
  2. `02-touch-drawing-and-signature` — אינטראקציית מגע, ציור חופשי וחתימה דיגיטלית.
  3. `03-game-loop-and-collisions` — לולאת משחק (`IDispatcherTimer`) וזיהוי התנגשויות (`RectF.IntersectsWith`).
  4. `04-grid-board-and-charts` — לוח משבצות (`PointF -> (Row, Col)`) וגרף עמודות דינמי.

> [!TIP]
> **זיהוי תוספות קוד במדריכים:** בכל מקום במדריכים שבו מוסיפים שורות לתוך קובץ קיים (`MauiProgram.cs`, `MauiBuilderExtensions.cs`, `AppShell.xaml`), השורות החדשות מודגשות ברקע ירוק עם סימן `+`.
