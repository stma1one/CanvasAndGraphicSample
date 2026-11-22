# משימה יישומית 4: בניית לוח משבצות מותאם אישית או דשבורד גרפי אינטראקטיבי

> [!IMPORTANT]
> **Branch בסיס למשימה:** `04-grid-board-and-charts`
>
> **מטרת המשימה:** להטמיע מיפוי קואורדינטות `PointF -> (Row, Col)` או ציור גרף נתונים מותאם אישית על `GraphicsView` — לקראת יישום ישיר בפרויקט האישי שלכם.

---

## 1. בחרו אחד משני המסלולים הבאים

### מסלול א' — משחק לוח משבצות `4x4` ("צבע את הלוח" / משחק הזיכרון)
בנו מסך חדש ב-`Flyout` עם לוח `4x4` (`16` משבצות) על גבי `GraphicsView`:
- לחיצה על משבצת הופכת את מצבה (למשל משבצת דלוקה/כבויה כמו **Lights Out**, או חושפת קלף צבעוני במשחק זיכרון).
- ה-`Service` יבצע את מיפוי `MapPointToCell(..., gridSize: 4)` ויחשב כמה משבצות נותרו לניצחון.
- מתחת ללוח, הציגו מד התקדמות (Progress Bar) או גרף עמודות קטן המצויר על `ICanvas` ומראה כמה מהלכים בוצעו.

### מסלול ב' — דשבורד מעקב אישי עם גרף עמודות + גרף עוגה (Pie Chart)
בנו מסך חדש ב-`Flyout` המציג נתונים מהתחום שבחרתם לפרויקט האישי (למשל: הוצאות לפי קטגוריה, שעות למידה בשבוע, ציונים במקצועות, או אימוני ספורט):
- אפשרות להוסיף/לעדכן ערכים דרך פקדי `Entry`/`Stepper` + כפתור `AddCommand` עם `CanExecute`.
- ציור גרף עמודות (`FillRoundedRectangle`) + תוויות ערכים (`DrawString`) על `GraphicsView`.
- **בונוס:** מתג שמחליף את התצוגה בין **גרף עמודות** ל**גרף עוגה** (באמצעות `canvas.DrawArc` / חישוב זוויות יחסיות מתוך `360` מעלות).

---

## 2. דרישות טכניות מחייבות

| תחום | דרישה |
| :--- | :--- |
| **DI Extensions** | רשמו את כל הרכיבים החדשים ב-`MauiBuilderExtensions.cs` (`RegisterServices`, `RegisterViewModels`, `RegisterViews`). |
| **Shell Flyout** | הוסיפו `<FlyoutItem>` חדש ב-`AppShell.xaml` למסך החדש. |
| **RTL + Canvas** | הדף ב-`FlowDirection="RightToLeft"`, כל `<GraphicsView>` ב-`FlowDirection="LeftToRight"`. |
| **Vanilla C# MVVM** | מימוש מפורש של `INotifyPropertyChanged` ו-`ICommand.CanExecute` ללא source generators. |
| **בדיקות יחידה** | כתבו לפחות **3 בדיקות `xunit.v3`** עבור ה-`Service` וה-`ViewModel` (מיפוי תאים / חישוב אחוזים בגרף / `CanExecute`). |

---

## 3. שאלות הבנה להגשה

1. מדוע שמרנו את `LastBoardBounds` בתוך `GridBoardDrawable` והעברנו אותו ל-`HandleBoardTap` במקום לחשב ישירות מול רוחב כל ה-`GraphicsView`?
2. בגרף עמודות, מה עלול לקרות אם כל הערכים הם `0` ונחלק ב-`entries.Max(e => e.Value)` בלי `Math.Max(3, ...)`?
3. כיצד הייתם משתמשים ב-`GraphicsView` (משלב 1, 2, 3 או 4) בתוך **הפרויקט האישי** שלכם לבגרות? כתבו 3–4 משפטים המתארים את המסך שתרצו לבנות.
