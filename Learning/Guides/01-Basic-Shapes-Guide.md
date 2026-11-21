# שלב 1: ארכיטקטורה, הזרקת תלויות (DI Extensions), תפריט Flyout וציור צורות 2D בסיסיות

> [!NOTE]
> **Branch תואם בפרויקט:** `01-architecture-and-basic-shapes`
>
> **מטרת השלב:** להקים תשתית מקצועית ונקייה לאפליקציית `.NET MAUI` בעברית (RTL) המבוססת על **Vanilla C# MVVM**, **DI Container עם Extension Methods**, ניווט **Shell Flyout**, ולצייר לראשונה צורות דו-ממדיות (2D) על גבי `GraphicsView` באמצעות `IDrawable` ו-`ICanvas`.

![מסך שלב 1 בפעולה על אמולטור Android — פלטת ים ותכלת (כפתור האיפוס נעול באמצעות CanExecute)](../Images/BasicShapes-live.png)

---

## 1. איך זה יעזור לפרויקט האישי שלך?

לפני שכותבים שורת קוד אחת, כדאי להבין למה התשתית שנבנה בשלב הזה היא הבסיס לכל רעיון גרפי בפרויקט הבגרות:
- **משחק 2D:** כל משחק בנוי מאותו עיקרון — ה-`ViewModel` וה-`Service` מחזיקים את המצב (מיקום שחקן, ניקוד, צבעים), וה-`IDrawable` רק **מצייר** אותם מחדש בכל פעם שקוראים ל-`Invalidate()`.
- **חתימה דיגיטלית / לוח ציור:** נשתמש באותו `GraphicsView`, ב-`PathF`, בצבעי קו (`StrokeColor`) ובעובי קו (`StrokeSize`) שנלמד ממש עכשיו.
- **גרפים ודשבורדים:** עמודות גרף, עיגולים ותוויות טקסט נבנים מאותן פקודות ציור (`FillRoundedRectangle`, `FillEllipse`, `DrawString`) וממערכת הצירים `RectF`.

---

## 2. צעד 1 — יצירת מחלקת הבסיס `BaseViewModel`

**מיקום הקובץ:** `CanvasAndGraphicSample/ViewModels/BaseViewModel.cs`

בפרויקט זה אנו עובדים בשיטת **Vanilla C# MVVM** — כלומר מממשים `INotifyPropertyChanged` ו-`ICommand` בצורה מפורשת ושקופה, כדי שתבינו בדיוק איך ה-`Binding` עובד מאחורי הקלעים (ותוכלו להסביר זאת בביטחון בבחינת הבגרות).

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// מחלקת בסיס עבור כל ה-ViewModels באפליקציה.
/// מממשת את INotifyPropertyChanged בצורה מפורשת (Vanilla C# MVVM).
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private bool _isLoading;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title
    {
        get => _title;
        set
        {
            if (_title == value)
                return;
            _title = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value)
                return;
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

### טבלת תכונות ופעולות — `BaseViewModel`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `PropertyChanged` | `event` | אירוע שפקדי ה-XAML מאזינים לו כדי להתעדכן אוטומטית כשהנתונים משתנים. |
| `Title` | `string` | כותרת המסך הנוכחי (לשימוש ב-`Title="{Binding Title}"`). |
| `IsLoading` | `bool` | מציין האם מתבצעת פעולה אסינכרונית (לחיבור ל-`ActivityIndicator` במקום `Page.IsBusy` המיושן). |
| `OnPropertyChanged` | `method` | מפעילה את האירוע `PropertyChanged` עבור המאפיין שקרא לה. |

> [!NOTE]
> **הסבר מנגנון שפה — `[CallerMemberName]` ואופרטור `?.`:**
> - התכונה `[CallerMemberName]` אומרת למהדר C# להשלים אוטומטית את שם המאפיין שקרא לפעולה (למשל `"Title"`), כך שאין צורך לכתוב מחרוזות ידניות שעלולות להכיל שגיאות כתיב.
> - הסימן `?.` (`Null-Conditional Operator`) בביטוי `PropertyChanged?.Invoke(...)` בודק קודם האם יש בכלל מאזינים לאירוע (כלומר אינו `null`). אם אין מאזינים — הפקודה מדלגת בבטחה במקום לזרוק `NullReferenceException`.

---

## 3. צעד 2 — מודל פלטת הצבעים (`CanvasThemePalette`) ושירות הצבעים (`IShapePaletteService`)

### א. המודל `Models/CanvasThemePalette.cs`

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
> - `record` ב-C# הוא טיפוס ייעודי למחזיקי נתונים (Data Models) שנוצרים פעם אחת ואינם משתנים אחר כך (**Immutable**).
> - היתרונות עבורנו:
>   1. **קוד תמציתי ונקי:** שורה אחת יוצרת אוטומטית בנאי (Constructor) ו-6 תכונות קריאה בלבד (`init`).
>   2. **השוואת ערכים (Value Equality):** שני מופעים של `record` עם אותם ערכים ייחשבו שווים (`==`), בניגוד ל-`class` שמשווה כתובות זיכרון.
>   3. **בטיחות:** אף מחלקה לא יכולה לשנות בטעות את צבע הרקע של הפלטה "ים ותכלת" באמצע הריצה.

### ב. ממשק השירות `Services/IShapePaletteService.cs` ומימושו `Services/ShapePaletteService.cs`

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

    public float ClampStrokeSize(float requestedSize)
    {
        return Math.Clamp(requestedSize, MinStrokeSize, MaxStrokeSize);
    }
}
```

### טבלת תכונות ופעולות — `ShapePaletteService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `MinStrokeSize` / `MaxStrokeSize` | `float` | מגדירים את הטווח החוקי של עובי קו המתאר (1 עד 10 פיקסלים). |
| `GetPalettes()` | `IReadOnlyList<CanvasThemePalette>` | מחזירה רשימת פלטות לקריאה בלבד כדי שה-ViewModel לא יוכל למחוק או להוסיף לה איברים. |
| `ClampStrokeSize(float)` | `float` | מבטיחה באמצעות `Math.Clamp` שהערך תמיד יישאר בין המינימום למקסימום. |

> [!NOTE]
> **הסבר מנגנון שפה — תחביר אוספים `[...]` ו-`IReadOnlyList<T>`:**
> - התחביר `[ item1, item2 ]` (Collection Expression ב-C# 12+) יוצר רשימה/מערך בצורה נקייה בלי לחזור על `new List<CanvasThemePalette> { ... }`.
> - החזרת `IReadOnlyList<T>` במקום `List<T>` היא החלטה ארכיטקטונית המגנה על המידע (Encapsulation): הצרכן יכול לקרוא פריטים לפי אינדקס (`_palettes[0]`), אך אינו יכול לקרוא ל-`Clear()` או `Add()`.

---

## 4. צעד 3 — ה-ViewModel של המסך (`BasicShapesViewModel`)

**מיקום הקובץ:** `CanvasAndGraphicSample/ViewModels/BasicShapesViewModel.cs`

נפרק את ה-ViewModel לשלושה תתי-בלוקים ברורים:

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

    /// <summary>אירוע המבקש מהדף לקרוא ל-GraphicsView.Invalidate().</summary>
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
> **הסבר מנגנון שפה — אופרטור `??` (Null-Coalescing) עם `throw`:**
> השורה `paletteService ?? throw new ArgumentNullException(...)` בודקת: אם `paletteService` אינו `null` — שמור אותו בשדה; אחרת — זרוק מיד שגיאה ברורה עם שם הפרמטר (`nameof`). כך תופסים תקלת רישום DI כבר ברגע היצירה ולא מאוחר יותר.

### תת-בלוק 3.2: תכונות מצב הציור (`ShowGrid`, `ShowFill`, `StrokeSize`, `SummaryText`)

```csharp
    public CanvasThemePalette SelectedPalette => _palettes[_paletteIndex];
    public string SelectedPaletteName => SelectedPalette.Name;

    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            if (_showGrid == value) return;
            _showGrid = value;
            OnPropertyChanged();
            OnVisualStateChanged();
        }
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

    public string StrokeSizeLabel => $"{StrokeSize:0} px";
    public string SummaryText =>
        $"פלטה: {SelectedPaletteName} | עובי קו: {StrokeSize:0}px | מילוי: {(ShowFill ? "פעיל" : "כבוי")} | רשת: {(ShowGrid ? "פעילה" : "כבויה")}";
```

> [!TIP]
> **למה משווים `Math.Abs(_strokeSize - clamped) < 0.001f` במקום `==`?**
> ב-C#, מספרים עשרוניים (`float`/`double`) עלולים לצבור סטיות דיוק זעירות בייצוג הבינארי. השוואה בעזרת הפרש קטן (`0.001f`) היא הרגל תכנותי נכון בגרפיקה ובמשחקים.

### תת-בלוק 3.3: רענון פקודות (`ChangeCanExecute`) ובקשת ציור מחדש (`RedrawRequested`)

```csharp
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
| `SelectedPalette` | `CanvasThemePalette` | הפלטה הפעילה כרגע — ה-`IDrawable` קורא ממנה את הצבעים. |
| `ShowGrid` / `ShowFill` | `bool` | שולטים בהצגת רשת הקואורדינטות ובמילוי הצורות; כל שינוי מעורר `RedrawRequested`. |
| `StrokeSize` | `float` | עובי קו המתאר (1..10), מוגבל אוטומטית על ידי `ClampStrokeSize`. |
| `NextPaletteCommand` | `ICommand` | עובר לפלטה הבאה באופן מחזורי (`(_paletteIndex + 1) % _palettes.Count`). |
| `IncreaseStrokeCommand` / `DecreaseStrokeCommand` | `ICommand` | מגדיל/מקטין עובי קו וננעל אוטומטית בגבול באמצעות `CanExecute`. |
| `ResetCommand` | `ICommand` | מאפס לברירת מחדל; פעיל רק אם המשתמש ביצע שינוי כלשהו (`HasNonDefaultSettings`). |
| `RedrawRequested` | `event` | מודיע ל-View שיש להפעיל `ShapesCanvas.Invalidate()` בלי לשבור את הפרדת ה-MVVM. |

---

## 5. צעד 4 — מחלקת הציור `BasicShapesDrawable` (`IDrawable`)

**מיקום הקובץ:** `CanvasAndGraphicSample/Controls/BasicShapesDrawable.cs`

ב-`.NET MAUI`, כל ציור דו-ממדי על `GraphicsView` מתבצע במחלקה המממשת את הממשק `IDrawable` ובעלת פעולה אחת: `Draw(ICanvas canvas, RectF dirtyRect)`.
- **`dirtyRect`** נותן לנו את רוחב וגובה משטח הציור בפועל (`dirtyRect.Width`, `dirtyRect.Height`), כך שהציור מתאים את עצמו אוטומטית לכל גודל מסך!
- ראשית הצירים **`(0, 0)`** נמצאת בפינה **השמאלית העליונה**: ציר `X` גדל ימינה, וציר `Y` גדל **כלפי מטה**.

### תת-בלוק 4.1: רקע, רשת ומלבן מעוגל + עיגול

```csharp
public void Draw(ICanvas canvas, RectF dirtyRect)
{
    var palette = _viewModel.SelectedPalette;

    // 1. מילוי רקע
    canvas.FillColor = palette.BackgroundColor;
    canvas.FillRectangle(dirtyRect);

    // 2. רשת קואורדינטות אופציונלית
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

### תת-בלוק 4.2: משולש באמצעות `PathF` וקו ישר עם נקודות קצה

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

### טבלת פעולות ציור עיקריות ב-`ICanvas`

| פעולה ב-`ICanvas` | מה היא מציירת? | מתי משתמשים בה בפרויקטים? |
| :--- | :--- | :--- |
| `FillRectangle` / `DrawRoundedRectangle` | מלבן מלא או מסגרת עם פינות מעוגלות | רקע מסך, כפתורים מותאמים, לבנים במשחק, עמודות בגרף |
| `FillEllipse` / `FillCircle` | אליפסה או עיגול מלא | כדורים במשחק, שחקנים, נקודות קצה, גרף עוגה |
| `PathF` (`MoveTo`, `LineTo`, `Close`) | מצולע או מסלול חופשי מכל מספר קודקודים | חתימה דיגיטלית, משולשים, חלליות, חצים |
| `DrawLine` | קו ישר בין שתי נקודות `(x1,y1)` ל-`(x2,y2)` | רשת לוח משחק (איקס-עיגול), צירים בגרף |
| `DrawString` | טקסט מיושר בתוך מלבן גבולות | כותרות, ניקוד על גבי משחק, תוויות צירים |
| `SaveState()` / `RestoreState()` | שומר ומשחזר צבעים ועובי קו | מונע מפעולת עזר (כמו ציור רשת) "ללכלך" את הגדרות הצבע של שאר הציור |

---

## 6. צעד 5 — דף התצוגה `BasicShapesPage.xaml` ו-Code-Behind

**מיקום הקבצים:** `CanvasAndGraphicSample/Views/BasicShapesPage.xaml` ו-`BasicShapesPage.xaml.cs`

### תת-בלוק 5.1: שלד הדף ופקד ה-`GraphicsView`

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:CanvasAndGraphicSample.ViewModels"
             x:Class="CanvasAndGraphicSample.Views.BasicShapesPage"
             x:DataType="vm:BasicShapesViewModel"
             FlowDirection="RightToLeft"
             Title="{Binding Title}">

    <Grid RowDefinitions="Auto,*,Auto" Padding="16" RowSpacing="12">
        <!-- אזור הציור הדו-ממדי -->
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
> **מלכודת נפוצה באפליקציות עברית (RTL) ב-Android!**
> כאשר הדף מוגדר כ-`FlowDirection="RightToLeft"`, מערכת Android עלולה **לשקף אופקית** גם את ה-`GraphicsView` — מה שיגרום לטקסט שמצויר עם `DrawString` להופיע בכתב ראי!
> **הפתרון הקבוע:** תמיד הגדירו `FlowDirection="LeftToRight"` ישירות על פקד ה-`<GraphicsView>` כדי לשמור על מערכת צירים תקנית (`(0,0)` בפינה השמאלית העליונה) וטקסט קריא.

### תת-בלוק 5.2: חיבור ה-`Drawable` והרשמה לאירוע ב-`BasicShapesPage.xaml.cs`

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

> [!TIP]
> **למה נרשמים ב-`OnAppearing` ומסירים רישום (`-=`) ב-`OnDisappearing`?**
> הסרת ההאזנה לאירוע כשהדף נסגר מונעת **דליפת זיכרון (Memory Leak)** — הרגל קריטי באפליקציות מובייל.

---

## 7. צעד 6 — הזרקת תלויות באמצעות Extension Methods (`MauiBuilderExtensions`) וחיבור ב-`MauiProgram.cs`

### א. יצירת `Extensions/MauiBuilderExtensions.cs`

```csharp
using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using CanvasAndGraphicSample.Views;

namespace CanvasAndGraphicSample.Extensions;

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
> **הסבר מנגנון שפה — `this MauiAppBuilder builder` (Extension Method) ו-`Singleton` מול `Transient`:**
> - המילה `this` לפני הפרמטר הראשון במחלקה `static` הופכת את הפעולה ל**פעולת הרחבה**, כך שאפשר לקרוא לה בשרשרת ישירות על `builder` (`builder.RegisterServices().RegisterViewModels().RegisterViews()`).
> - **`AddSingleton`:** יוצר מופע אחד משותף לכל חיי האפליקציה (מתאים לשירותים כמו `ShapePaletteService`).
> - **`AddTransient`:** יוצר מופע חדש ונקי בכל פעם שמנווטים למסך (מתאים ל-Pages ו-ViewModels).

### ב. עדכון קובץ קיים: `MauiProgram.cs` (השורות החדשות מודגשות בירוק)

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

---

## 8. צעד 7 — הוספת תפריט צד (`FlyoutItem`) בקובץ הקיים `AppShell.xaml`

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
        <ShellContent <!-- [+] -->
            Title="צורות בסיסיות" <!-- [+] -->
            ContentTemplate="{DataTemplate views:BasicShapesPage}" <!-- [+] -->
            Route="BasicShapesPage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
</Shell>
```

---

## 9. תוצאה חיה ובדיקות אימות (`xunit.v3` + אמולטור Android)

לאחר לחיצה על **"החלף פלטת צבעים"**, ה-ViewModel עובר לפלטה "שקיעה חמה", מפעיל את `RedrawRequested` (ה-Canvas נצבע מחדש), וכפתור **"איפוס ברירת מחדל"** הופך לפעיל אוטומטית בזכות `ResetCommand.ChangeCanExecute()`:

![מסך שלב 1 לאחר החלפת פלטת הצבעים ל"שקיעה חמה" — כפתור האיפוס זמין כעת](../Images/BasicShapes-palette2-live.png)

### בדיקות יחידה שבוצעו (`BasicShapesTests.cs`)
- `ShapePaletteService_ClampStrokeSize_ClampsToAllowedBounds`: מוודאת שהעובי תמיד תחום בין `1` ל-`10`.
- `BasicShapesViewModel_InitialState_HasDefaultValuesAndResetDisabled`: מוודאת שברירת המחדל תקינה וש-`ResetCommand.CanExecute(null)` מחזיר `false`.
- `IncreaseStrokeCommand_AtMaxStrokeSize_CannotExecute` ו-`DecreaseStrokeCommand_AtMinStrokeSize_CannotExecute`: מוודאות נעילת כפתורים בקצוות.
- `NextPaletteCommand_CyclesThroughPalettesAndRequestsRedraw`: מוודאת החלפת פלטה והרמת `RedrawRequested`.
