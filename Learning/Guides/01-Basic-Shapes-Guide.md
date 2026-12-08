# שלב 1: היכרות עם Canvas, ארכיטקטורת MVVM/DI, תפריט Flyout וציור צורות 2D בסיסיות

> [!NOTE]
> **Branch תואם בפרויקט:** `01-architecture-and-basic-shapes`
>
> **מטרת השלב:** להבין מאפס **מה זה Canvas ב-.NET MAUI ואיך עובדים איתו**, להכיר את כל המחלקות המעורבות ואת החלוקה ביניהן (מי אחראי על מה), להגדיר הזרקת תלויות (`DI`) עם Extension Methods ותפריט `Flyout`, ולצייר צורות 2D בסיסיות (`Rect`, `Ellipse`, `PathF`, `Line`, `Text`).

![מסך שלב 1 בפעולה על אמולטור Android — פלטת ים ותכלת (כפתור האיפוס נעול באמצעות CanExecute)](../Images/BasicShapes-live.png)

---

## 1. רגע לפני הקוד — מה זה Canvas ב-.NET MAUI ואיך עובדים איתו?

ב-XAML רגיל אנו שמים פקדים מוכנים (`Button`, `Label`, `Border`). אבל מה עושים כשרוצים לצייר **משחק דו-ממדי**, **חתימה דיגיטלית ביד חופשית**, **לוח איקס-עיגול** או **גרף עמודות מותאם אישית**? בשביל זה קיים מנגנון הגרפיקה המובנה של `.NET MAUI` (`Microsoft.Maui.Graphics`).

כדי להבין "מי נגד מי", דמיינו **צייר שמצייר תמונה בתוך מסגרת על הקיר**:

| מושג ב-.NET MAUI | דימוי מהעולם האמיתי | מה התפקיד שלו בפועל? |
| :--- | :--- | :--- |
| **`GraphicsView`** | **המסגרת על הקיר** (פקד XAML) | הפקד ששמים בתוך ה-XAML (כמו `Image` או `Label`). הוא תופס מקום על המסך, קולט מגע אצבע, ומחזיק הפניה ל"צייר" שלו (`Drawable`). |
| **`IDrawable`** | **הצייר** (מחלקת C# שאנחנו כותבים) | מחלקה שמממשת את הפעולה `Draw(ICanvas canvas, RectF dirtyRect)`. היא יודעת **איך** לצייר צורות, אבל לא מנהלת לוגיקה עסקית או כפתורים. |
| **`ICanvas`** | **בד הציור + המכחול** | הפרמטר `canvas` שמועבר אוטומטית לתוך `Draw`. עליו מפעילים פקודות ציור כמו `FillRectangle`, `DrawEllipse`, `DrawLine`, `DrawString`. |
| **`RectF dirtyRect`** | **מידות הבד בפיקסלים** | מלבן המכיל את `Width` ו-`Height` של משטח הציור. כך נחשב מיקומים **באופן יחסי** לכל גודל מסך. |
| **`Invalidate()`** | **"צייר, תצייר מחדש!"** | ה-`GraphicsView` לא מצייר מחדש מעצמו כשהנתונים ב-ViewModel משתנים. בכל פעם שצבע או עובי קו משתנים — קוראים ל-`ShapesCanvas.Invalidate()`, וזה מפעיל שוב את `Draw(...)`. |

![תרשים זרימה שלב 1 — לחיצה במסך ← ViewModel & Service ← Invalidate ו-Draw](../Images/01-Basic-Shapes-Sequence-Flow-overview.png)

> [!TIP]
> **איך הכול עובד יחד בזמן ריצה? (תזרים העבודה המלא)**
> 1. המשתמש לוחץ על כפתור **"החלף פלטת צבעים"** ב-`BasicShapesPage.xaml`.
> 2. הכפתור מפעיל את `NextPaletteCommand` בתוך `BasicShapesViewModel`.
> 3. ה-`ViewModel` מעדכן את `SelectedPalette` ומרים אירוע בשם `RedrawRequested`.
> 4. ה-Code-Behind (`BasicShapesPage.xaml.cs`) מאזין לאירוע וקורא ל-`ShapesCanvas.Invalidate()`.
> 5. פקד ה-`GraphicsView` קורא אוטומטית ל-`BasicShapesDrawable.Draw(canvas, dirtyRect)`.
> 6. ה-`Drawable` קורא את הצבעים החדשים מה-`ViewModel` ומצייר את כל הצורות מחדש על המסך!

---

## 2. מפת המחלקות בשלב 1 — מי אחראי על מה?

לפני שניגש לכתיבת הקבצים, זוהי תמונת המצב המלאה של כל המחלקות שנבנה בשלב הזה:

| מחלקה / קובץ | שכבה (תיקייה) | מה היא מייצגת ולמה צריך אותה? | עם מי היא עובדת? |
| :--- | :--- | :--- | :--- |
| **`CanvasThemePalette`** | `Models/` | **ערכת צבעים אחת** (רקע, מילוי ראשי, מילוי משני, קו מתאר ורשת). במקום לכתוב קודי צבע קשיחים (`#2563EB`) בתוך הציור, אורזים אותם במודל מסודר שאפשר להחליף בלחיצת כפתור. | נוצרת ב-`ShapePaletteService` ונקראת ב-`BasicShapesDrawable`. |
| **`IShapePaletteService` / `ShapePaletteService`** | `Services/` | **ספק הנתונים וחוקי הגבולות:** מחזיק את רשימת הפלטות הזמינות ואת הפעולה `ClampStrokeSize` המגבילה עובי קו לטווח `1..10`. | מוזרק ל-`BasicShapesViewModel` דרך DI. |
| **`BaseViewModel`** | `ViewModels/` | מחלקת הבסיס המוכרת למימוש `INotifyPropertyChanged` (`Title`, `IsLoading`, `OnPropertyChanged`). | אב של כל ה-ViewModels באפליקציה. |
| **`BasicShapesViewModel`** | `ViewModels/` | **מנהל מצב המסך:** שומר איזו פלטה נבחרה, האם הרשת/מילוי פעילים, מה עובי הקו, ואת הפקודות (`ICommand`). לא מכיר פקדי UI! | מקבל `IShapePaletteService`, משדר `RedrawRequested` לדף. |
| **`BasicShapesDrawable`** | `Controls/` | **הצייר (`IDrawable`):** מממש את `Draw(ICanvas, RectF)` ומצייר רשת, מלבן מעוגל, עיגול, משולש וקו לפי הנתונים ב-ViewModel. | מחובר ל-`ShapesCanvas.Drawable` וקורא נתונים מ-`BasicShapesViewModel`. |
| **`BasicShapesPage`** | `Views/` | **המסך ב-XAML + Code-Behind:** מציג את ה-`GraphicsView` והכפתורים, ומקשר בין `RedrawRequested` ל-`ShapesCanvas.Invalidate()`. | מקבל `BasicShapesViewModel` ב-DI. |
| **`MauiBuilderExtensions`** | `Extensions/` | **מרכז רישום ה-DI:** פעולות הרחבה (`RegisterServices`, `RegisterViewModels`, `RegisterViews`) שמשאירות את `MauiProgram.cs` נקי. | נקרא מתוך `MauiProgram.cs`. |

---

## 3. איך התשתית הזו משרתת את הפרויקט האישי שלך?

- **משחק 2D:** ה-`ViewModel`/`Service` שומרים את מיקומי השחקנים והניקוד, וה-`IDrawable` רק מצייר אותם מחדש בכל `Invalidate()`.
- **חתימה דיגיטלית / לוח ציור:** מבוססים על אותו `GraphicsView`, `PathF`, `StrokeColor` ו-`StrokeSize`.
- **גרפים ודשבורדים:** עמודות גרף ותוויות נבנים מאותן פקודות ציור (`FillRoundedRectangle`, `DrawString`) וממערכת הצירים `RectF`.

---

## 4. צעד 1 — מחלקת הבסיס `BaseViewModel` (תזכורת קצרה)

**מיקום הקובץ:** `CanvasAndGraphicSample/ViewModels/BaseViewModel.cs`

כיוון שאנחנו כבר מכירים את תפקיד `BaseViewModel` (`INotifyPropertyChanged`, `Title`, `IsLoading` ו-`OnPropertyChanged`), ניצור אותו כבסיס אחיד לכל ארבעת השלבים בסדנה (בסגנון **Vanilla C# MVVM** ללא Source Generators):

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CanvasAndGraphicSample.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private bool _isLoading;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title
    {
        get => _title;
        set { if (_title == value) return; _title = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { if (_isLoading == value) return; _isLoading = value; OnPropertyChanged(); }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
```

---

## 5. צעד 2 — מודל פלטת הצבעים (`CanvasThemePalette`) ושירות הצבעים (`ShapePaletteService`)

### א. מה זה `CanvasThemePalette`? (`Models/CanvasThemePalette.cs`)

כאשר מציירים על `Canvas`, לכל סצנה יש כמה צבעים שעובדים יחד (צבע רקע, צבע מילוי ראשי, צבע משני, צבע קו מתאר וצבע רשת). כדי שנוכל להחליף בין עיצובים שלמים ("ים ותכלת", "שקיעה חמה", "יער וטבע") בלחיצה אחת, אנו מגדירים מודל בשם `CanvasThemePalette` שאורז את כל 6 הערכים לאובייקט אחד:

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת ערכת צבעים בלתי-משתנה (Immutable) לציור צורות על ה-Canvas.
/// </summary>
public record CanvasThemePalette(
    string Name,
    Color BackgroundColor,
    Color PrimaryShapeColor,
    Color AccentShapeColor,
    Color StrokeColor,
    Color GridColor);
```

> [!IMPORTANT]
> **שיקול עיצובי — למה בחרנו ב-`record` במקום ב-`class` רגילה?**
> - `record` ב-C# הוא טיפוס ייעודי למחזיקי נתונים (Data Models) שאינם משתנים לאחר יצירתם (**Immutable**).
> - שורה אחת יוצרת אוטומטית בנאי ו-6 תכונות קריאה בלבד, נותנת השוואת ערכים אוטומטית (`==`), ומונעת שינוי אקראי של צבעי הפלטה בזמן ריצה.

### ב. מה זה `IShapePaletteService` ו-`ShapePaletteService`? (`Services/`)

כדי שה-`ViewModel` לא יכיל רשימות צבעים קשיחות בתוכו וכדי שנוכל לבדוק את לוגיקת הגבלת עובי הקו ב-`xunit.v3`, אנו מפרידים את אספקת הפלטות והגבולות לשירות ייעודי:

#### תכונות ופעולות — `ShapePaletteService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `MinStrokeSize` / `MaxStrokeSize` | `float` (`1f` / `10f`) | גבולות עובי הקו המותרים לציור על ה-`Canvas`. |
| `GetPalettes()` | `IReadOnlyList<CanvasThemePalette>` | מחזירה את רשימת ערכות הצבעים המוכנות ("ים ותכלת", "שקיעה חמה", "יער וטבע"). |
| `ClampStrokeSize(float)` | `float` | תוחמת כל עובי מבוקש לטווח החוקי `1..10` (`Math.Clamp`). |

```csharp
using CanvasAndGraphicSample.Models;

namespace CanvasAndGraphicSample.Services;

public interface IShapePaletteService
{
    IReadOnlyList<CanvasThemePalette> GetPalettes();
    float ClampStrokeSize(float requestedSize);
    float MinStrokeSize { get; }
    float MaxStrokeSize { get; }
}
```

```csharp
using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

public class ShapePaletteService : IShapePaletteService
{
    private readonly IReadOnlyList<CanvasThemePalette> _palettes;

    public float MinStrokeSize => 1f;
    public float MaxStrokeSize => 10f;

    public ShapePaletteService()
    {
        _palettes =
        [
            new CanvasThemePalette("ים ותכלת", Color.FromArgb("#F0F9FF"),
                Color.FromArgb("#2563EB"), Color.FromArgb("#0EA5E9"),
                Color.FromArgb("#1E3A8A"), Color.FromArgb("#CBD5E1")),
            new CanvasThemePalette("שקיעה חמה", Color.FromArgb("#FFF7ED"),
                Color.FromArgb("#EA580C"), Color.FromArgb("#F59E0B"),
                Color.FromArgb("#7C2D12"), Color.FromArgb("#FED7AA")),
            new CanvasThemePalette("יער וטבע", Color.FromArgb("#F0FDF4"),
                Color.FromArgb("#16A34A"), Color.FromArgb("#14B8A6"),
                Color.FromArgb("#14532D"), Color.FromArgb("#BBF7D0"))
        ];
    }

    public IReadOnlyList<CanvasThemePalette> GetPalettes() => _palettes;
    public float ClampStrokeSize(float requestedSize) => Math.Clamp(requestedSize, MinStrokeSize, MaxStrokeSize);
}
```

### טבלת תכונות ופעולות — `ShapePaletteService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `MinStrokeSize` / `MaxStrokeSize` | `float` | מגדירים את הטווח החוקי של עובי קו המתאר (`1` עד `10` פיקסלים). |
| `GetPalettes()` | `IReadOnlyList<CanvasThemePalette>` | מחזירה רשימה לקריאה בלבד (מגנה מפני מחיקה/שינוי חיצוני). |
| `ClampStrokeSize(float)` | `float` | מבטיחה באמצעות `Math.Clamp` שהערך תמיד יישאר בתחום המותר. |

> [!NOTE]
> **מנגנון שפה — תחביר אוספים `[...]` ו-`IReadOnlyList<T>`:**
> התחביר `[ ... ]` (C# 12+) יוצר רשימה בצורה קצרה ונקייה, והחזרת `IReadOnlyList<T>` מבטיחה כימוס (Encapsulation): הצרכן יכול לקרוא פריטים, אך אינו יכול לבצע `Clear()` או `Add()`.

---

## 6. צעד 3 — ה-ViewModel של המסך (`BasicShapesViewModel`)

**מיקום הקובץ:** `CanvasAndGraphicSample/ViewModels/BasicShapesViewModel.cs`

**תפקיד המחלקה:** לשמור את כל מצב המסך (פלטה נבחרת, האם להציג רשת/מילוי, עובי קו) ולחשוף פקודות לכפתורים. חשוב לשים לב: ה-`ViewModel` **אינו מחזיק הפניה ל-`GraphicsView`** — במקום זאת הוא מרים את האירוע `RedrawRequested`, והדף אחראי לקרוא ל-`Invalidate()`.

### תת-בלוק 3.1: שדות, אירוע `RedrawRequested` ובנאי עם DI

```csharp
public class BasicShapesViewModel : BaseViewModel
{
    private const float DefaultStrokeSize = 3f;
    private readonly IShapePaletteService _paletteService;
    private readonly IReadOnlyList<CanvasThemePalette> _palettes;
    private int _paletteIndex;
    private bool _showGrid = true;
    private bool _showFill = true;
    private float _strokeSize = DefaultStrokeSize;

    private readonly Command _nextPaletteCommand;
    private readonly Command _increaseStrokeCommand;
    private readonly Command _decreaseStrokeCommand;
    private readonly Command _resetCommand;

    /// <summary>מודיע ל-View שיש להפעיל GraphicsView.Invalidate().</summary>
    public event EventHandler? RedrawRequested;

    public BasicShapesViewModel(IShapePaletteService paletteService)
    {
        _paletteService = paletteService ?? throw new ArgumentNullException(nameof(paletteService));
        _palettes = _paletteService.GetPalettes();
        Title = "שלב 1: צורות בסיסיות על Canvas";

        _nextPaletteCommand = new Command(SwitchToNextPalette, () => _palettes.Count > 1);
        _increaseStrokeCommand = new Command(
            () => StrokeSize = _paletteService.ClampStrokeSize(StrokeSize + 1f),
            () => StrokeSize < _paletteService.MaxStrokeSize);
        _decreaseStrokeCommand = new Command(
            () => StrokeSize = _paletteService.ClampStrokeSize(StrokeSize - 1f),
            () => StrokeSize > _paletteService.MinStrokeSize);
        _resetCommand = new Command(ResetToDefaults, HasNonDefaultSettings);
    }
```

> [!NOTE]
> **מנגנון שפה — אופרטור `??` עם `throw`:**
> `paletteService ?? throw new ArgumentNullException(...)` בודק שהשירות אכן הוזרק מה-DI Container. אם שכחנו לרשום אותו, נקבל מיד שגיאה מדויקת עם שם הפרמטר.

### תת-בלוק 3.2: תכונות המצב ורענון הפקודות (`OnVisualStateChanged`)

```csharp
    public CanvasThemePalette SelectedPalette => _palettes[_paletteIndex];
    public string SelectedPaletteName => SelectedPalette.Name;

    public bool ShowGrid
    {
        get => _showGrid;
        set { if (_showGrid == value) return; _showGrid = value; OnPropertyChanged(); OnVisualStateChanged(); }
    }

    public float StrokeSize
    {
        get => _strokeSize;
        set
        {
            float clamped = _paletteService.ClampStrokeSize(value);
            if (Math.Abs(_strokeSize - clamped) < 0.001f) return;
            _strokeSize = clamped;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StrokeSizeLabel));
            OnVisualStateChanged();
        }
    }

    private void OnVisualStateChanged()
    {
        OnPropertyChanged(nameof(SummaryText));
        _increaseStrokeCommand.ChangeCanExecute();
        _decreaseStrokeCommand.ChangeCanExecute();
        _resetCommand.ChangeCanExecute();
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
```

### טבלת תכונות ופעולות — `BasicShapesViewModel`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `SelectedPalette` | `CanvasThemePalette` | הפלטה הפעילה כרגע — ה-`BasicShapesDrawable` קורא ממנה את הצבעים. |
| `ShowGrid` / `ShowFill` | `bool` | שולטים בהצגת הרשת ובמילוי הצורות; כל שינוי מעורר `RedrawRequested`. |
| `StrokeSize` | `float` | עובי קו המתאר (`1..10`), מוגבל אוטומטית דרך `ClampStrokeSize`. |
| `NextPaletteCommand` | `ICommand` | עובר לפלטה הבאה באופן מחזורי (`(_paletteIndex + 1) % _palettes.Count`). |
| `IncreaseStrokeCommand` / `DecreaseStrokeCommand` | `ICommand` | מגדיל/מקטין עובי קו וננעל בגבולות באמצעות `CanExecute`. |
| `ResetCommand` | `ICommand` | מאפס לברירת מחדל; פעיל רק אם המשתמש שינה הגדרה כלשהי. |
| `RedrawRequested` | `event` | גשר נקי ל-View לקריאה ל-`ShapesCanvas.Invalidate()`. |

---

## 7. צעד 4 — מחלקת הציור `BasicShapesDrawable` (`IDrawable`)

**מיקום הקובץ:** `CanvasAndGraphicSample/Controls/BasicShapesDrawable.cs`

**תפקיד המחלקה:** זהו "הצייר" שלנו! היא מממשת את `IDrawable` ומקבלת את `BasicShapesViewModel` בבנאי כדי לדעת **מה** לצייר (צבעים, עובי, רשת, מילוי). שימו לב למערכת הצירים של `ICanvas`:
- הנקודה **`(0, 0)`** היא בפינה **השמאלית העליונה**.
- ציר **`X`** גדל **ימינה**, וציר **`Y`** גדל **כלפי מטה**.

### תת-בלוק 4.1: רקע, רשת, מלבן מעוגל ועיגול

```csharp
public void Draw(ICanvas canvas, RectF dirtyRect)
{
    var palette = _viewModel.SelectedPalette;

    // 1. צביעת רקע כל משטח הציור
    canvas.FillColor = palette.BackgroundColor;
    canvas.FillRectangle(dirtyRect);

    // 2. רשת קואורדינטות אופציונלית להמחשת ציר X וציר Y
    if (_viewModel.ShowGrid)
        DrawCoordinateGrid(canvas, dirtyRect, palette.GridColor, palette.StrokeColor);

    canvas.StrokeColor = palette.StrokeColor;
    canvas.StrokeSize = _viewModel.StrokeSize;

    float padding = 24f;
    float colWidth = (dirtyRect.Width - padding * 3) / 2f;
    float rowHeight = (dirtyRect.Height - padding * 3 - 28f) / 2f;
    float topOffset = 28f;

    // 3. מלבן עם פינות מעוגלות
    var roundedRect = new RectF(padding, topOffset + padding, colWidth, rowHeight);
    if (_viewModel.ShowFill)
    {
        canvas.FillColor = palette.PrimaryShapeColor;
        canvas.FillRoundedRectangle(roundedRect, 16f);
    }
    canvas.DrawRoundedRectangle(roundedRect, 16f);
```

### תת-בלוק 4.2: משולש עם `PathF` וקו ישר עם נקודות קצה

```csharp
    // 5. משולש בעזרת PathF (מסלול וקטורי חופשי)
    float triLeft = padding;
    float triTop = topOffset + padding * 2 + rowHeight;
    var trianglePath = new PathF();
    trianglePath.MoveTo(triLeft + colWidth / 2f, triTop);
    trianglePath.LineTo(triLeft + colWidth, triTop + rowHeight);
    trianglePath.LineTo(triLeft, triTop + rowHeight);
    trianglePath.Close();

    if (_viewModel.ShowFill)
    {
        canvas.FillColor = palette.AccentShapeColor;
        canvas.FillPath(trianglePath);
    }
    canvas.DrawPath(trianglePath);

    // 6. קו ישר עם קצוות מעוגלים
    canvas.StrokeLineCap = LineCap.Round;
    canvas.DrawLine(lineLeft + 10f, lineTop + rowHeight - 16f, lineLeft + colWidth - 10f, lineTop + 16f);
```

### טבלת פעולות ציור מרכזיות ב-`ICanvas`

| פעולה ב-`ICanvas` | מה היא מציירת? | דוגמת שימוש בפרויקט אישי |
| :--- | :--- | :--- |
| `FillRectangle` / `DrawRoundedRectangle` | מלבן מלא או מסגרת מעוגלת | רקע, לבנים במשחק, עמודות בגרף |
| `FillEllipse` / `FillCircle` | אליפסה או עיגול מלא | כדורים, שחקנים, גרף עוגה |
| `PathF` (`MoveTo`, `LineTo`, `Close`) | מצולע או קו חופשי | חתימה דיגיטלית, משולשים, כוכבים, חלליות |
| `DrawLine` | קו ישר בין שתי נקודות | רשת לוח משחק (איקס-עיגול), צירי גרף |
| `DrawString` | טקסט בתוך מלבן גבולות | כותרות, ניקוד, תוויות צירים |
| `SaveState()` / `RestoreState()` | שומר ומשחזר צבעים ועובי קו | מונע מפעולת עזר לשנות את הגדרות הצבע של שאר הציור |

---

## 8. צעד 5 — דף התצוגה `BasicShapesPage` וחיבור ה-`GraphicsView`

**מיקום הקבצים:** `Views/BasicShapesPage.xaml` ו-`Views/BasicShapesPage.xaml.cs`

### תת-בלוק 5.1: פקד ה-`GraphicsView` ב-XAML

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:CanvasAndGraphicSample.ViewModels"
             x:Class="CanvasAndGraphicSample.Views.BasicShapesPage"
             x:DataType="vm:BasicShapesViewModel"
             FlowDirection="RightToLeft"
             Title="{Binding Title}">

    <Grid RowDefinitions="Auto,*,Auto" Padding="16" RowSpacing="12">
        <Border Grid.Row="1" Stroke="{StaticResource Primary}"
                StrokeThickness="2" StrokeShape="RoundRectangle 14" Padding="2">
            <GraphicsView x:Name="ShapesCanvas"
                          AutomationId="BasicShapesCanvas"
                          FlowDirection="LeftToRight"
                          HorizontalOptions="Fill"
                          VerticalOptions="Fill" />
        </Border>
    </Grid>
</ContentPage>
```

> [!WARNING]
> **מלכודת חשובה באפליקציות עברית (RTL) ב-Android!**
> כשהדף מוגדר `FlowDirection="RightToLeft"`, מערכת Android עלולה לשקף אופקית את ה-`GraphicsView` ולצייר טקסט בכתב ראי! תמיד הגדירו `FlowDirection="LeftToRight"` ישירות על כל `<GraphicsView>`.

### תת-בלוק 5.2: חיבור ה-`Drawable` והרשמה ל-`RedrawRequested` ב-Code-Behind

```csharp
public partial class BasicShapesPage : ContentPage
{
    private readonly BasicShapesViewModel _viewModel;

    public BasicShapesPage(BasicShapesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        ShapesCanvas.Drawable = new BasicShapesDrawable(_viewModel);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RedrawRequested += OnRedrawRequested;
        ShapesCanvas.Invalidate();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.RedrawRequested -= OnRedrawRequested;
    }

    private void OnRedrawRequested(object? sender, EventArgs e) => ShapesCanvas.Invalidate();
}
```

---

## 9. צעד 6 — הזרקת תלויות (`MauiBuilderExtensions`) ועדכון `MauiProgram.cs` ו-`AppShell.xaml`

### א. יצירת `Extensions/MauiBuilderExtensions.cs`

כדי ש-`MauiProgram.cs` יישאר קצר וקריא גם כשהאפליקציה תגדל לעשרות מסכים, אנו כותבים **פעולות הרחבה (`Extension Methods`)** ל-`MauiAppBuilder`:

```csharp
public static class MauiBuilderExtensions
{
    public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<IShapePaletteService, ShapePaletteService>();
        return builder;
    }

    public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<BasicShapesViewModel>();
        return builder;
    }

    public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<BasicShapesPage>();
        return builder;
    }
}
```

> [!NOTE]
> **מנגנון שפה — `this MauiAppBuilder` ו-`Singleton` מול `Transient`:**
> המילה `this` לפני הפרמטר הראשון הופכת את הפעולה ל-Extension Method שניתן לשרשר (`builder.RegisterServices().RegisterViewModels().RegisterViews()`). `AddSingleton` יוצר מופע אחד משותף לשירות, בעוד `AddTransient` יוצר מופע חדש לכל פתיחת מסך.

### ב. תוספת לקובץ הקיים `MauiProgram.cs` (השורות החדשות מודגשות בירוק)

```csharp
#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using CanvasAndGraphicSample.Extensions; // [+]
using Microsoft.Extensions.Logging;

namespace CanvasAndGraphicSample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .RegisterServices() // [+]
            .RegisterViewModels() // [+]
            .RegisterViews(); // [+]

        return builder.Build();
    }
}
```

### ג. תוספת לקובץ הקיים `AppShell.xaml`

```xml
<Shell
    x:Class="CanvasAndGraphicSample.AppShell"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:views="clr-namespace:CanvasAndGraphicSample.Views" <!-- [+] -->
    FlowDirection="RightToLeft" <!-- [+] -->
    FlyoutBehavior="Flyout" <!-- [+] -->
    Title="סדנת Canvas וגרפיקה"> <!-- [+] -->

    <FlyoutItem Title="שלב 1: צורות בסיסיות" Route="BasicShapesFlyout"> <!-- [+] -->
        <ShellContent Title="צורות בסיסיות" <!-- [+] -->
                      ContentTemplate="{DataTemplate views:BasicShapesPage}" <!-- [+] -->
                      Route="BasicShapesPage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
</Shell>
```

---

## 10. תוצאה חיה ובדיקות יחידה (`BasicShapesTests.cs`)

לאחר לחיצה על **"החלף פלטת צבעים"**, ה-ViewModel עובר לפלטה "שקיעה חמה", ה-Canvas מצויר מחדש, וכפתור האיפוס נפתח אוטומטית בזכות `CanExecute`:

![מסך שלב 1 לאחר החלפת פלטת הצבעים ל"שקיעה חמה" — כפתור האיפוס זמין כעת](../Images/BasicShapes-palette2-live.png)

- `ShapePaletteService_ClampStrokeSize_ClampsToAllowedBounds`: מוודאת שהעובי תחום בין `1` ל-`10`.
- `BasicShapesViewModel_InitialState_HasDefaultValuesAndResetDisabled`: מוודאת ברירת מחדל ונעילת כפתור איפוס.
- `NextPaletteCommand_CyclesThroughPalettesAndRequestsRedraw`: מוודאת החלפת פלטה והרמת `RedrawRequested`.
