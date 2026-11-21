# שלב 2: אינטראקציית מגע, ציור חופשי וחתימה דיגיטלית

> [!NOTE]
> **Branch תואם בפרויקט:** `02-touch-drawing-and-signature` (מצטבר על גבי שלב 1)
>
> **מטרת השלב:** להפוך את ה-`GraphicsView` ממשטח תצוגה סטטי למשטח **אינטראקטיבי** המגיב למגע אצבע (`StartInteraction`, `DragInteraction`, `EndInteraction`), לאסוף משיכות עט (`DrawingStroke`), לאמת חתימה דיגיטלית לפי מספר נקודות ומלבן תוחם (`RectF`), ולייצא אותה כקובץ וקטורי (`SVG`).

![מסך החתימה הדיגיטלית לפני חתימה — כפתורי בטל קו, נקה ושמור נעולים באמצעות CanExecute](../Images/Signature-live.png)

---

## 1. איך זה יעזור לפרויקט האישי שלך?

- **חתימה דיגיטלית (אישור משלוח, טופס רפואי, חוזה, אישור הורים):** המודל `DrawingStroke` והשירות `SignatureService` מוכנים כמעט כפי שהם לשילוב בכל אפליקציית עסקים או ניהול.
- **אפליקציית ציור / מחברת חכמה:** אותו מנגנון `PathF` + בחירת צבע ועובי + `Undo` הוא הבסיס ללוח מחיק דיגיטלי.
- **משחקי מגע (גרירת אובייקט / חיתוך כמו Fruit Ninja):** האירועים `StartInteraction` ו-`DragInteraction` מספקים את קואורדינטות האצבע (`PointF`) בזמן אמת — בדיוק מה שצריך לשליטה בשחקן (ונשתמש בזה גם בשלב 3!).

---

## 2. צעד 1 — יצירת המודלים `DrawingStroke` ו-`SignatureValidationResult`

### א. `Models/DrawingStroke.cs` — ייצוג משיכת עט אחת

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת משיכת מכחול / עט רציפה אחת על גבי ה-Canvas (מרגע נגיעה ועד הרמת האצבע).
/// </summary>
public class DrawingStroke
{
    private const float MinPointDistance = 1.5f;
    private readonly List<PointF> _points = [];

    public Color StrokeColor { get; }
    public float StrokeSize { get; }
    public IReadOnlyList<PointF> Points => _points;

    public DrawingStroke(Color strokeColor, float strokeSize, PointF startPoint)
    {
        StrokeColor = strokeColor;
        StrokeSize = strokeSize;
        _points.Add(startPoint);
    }

    public bool TryAddPoint(PointF nextPoint)
    {
        if (_points.Count == 0)
        {
            _points.Add(nextPoint);
            return true;
        }

        PointF last = _points[^1];
        float dx = nextPoint.X - last.X;
        float dy = nextPoint.Y - last.Y;
        if ((dx * dx) + (dy * dy) < MinPointDistance * MinPointDistance)
            return false;

        _points.Add(nextPoint);
        return true;
    }
}
```

### טבלת תכונות ופעולות — `DrawingStroke`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `StrokeColor` / `StrokeSize` | `Color` / `float` | שומרים את הצבע והעובי שנבחרו בזמן תחילת המשיכה (כך שינוי צבע בהמשך לא יצבע מחדש קווים ישנים!). |
| `Points` | `IReadOnlyList<PointF>` | אוסף נקודות המשיכה לקריאה בלבד. |
| `TryAddPoint(PointF)` | `bool` | מוסיפה נקודה רק אם האצבע זזה לפחות `1.5` פיקסלים מהנקודה האחרונה — חוסך זיכרון ומאיץ את הציור. |

> [!NOTE]
> **הסבר מנגנוני שפה ומתמטיקה:**
> - **אינדקס מהסוף (`_points[^1]`):** ב-C# מודרני, הסימן `^1` פירושו "האיבר האחרון ברשימה" (שקול ל-`_points[_points.Count - 1]`).
> - **למה השווינו מרחק בריבוע `(dx*dx + dy*dy) < d*d` בלי `Math.Sqrt`?** חישוב שורש ריבועי (`Sqrt`) יקר יותר למעבד. מכיוון ששני האגפים חיוביים, השוואת הריבועים נותנת את אותה תוצאה בדיוק והרבה יותר מהר — טריק בסיסי בגרפיקה ובמשחקים!

### ב. `Models/SignatureValidationResult.cs`

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

public record SignatureValidationResult(
    bool IsValid,
    string Message,
    int TotalPoints,
    RectF BoundingBox);
```

---

## 3. צעד 2 — שירות החתימה הדיגיטלית (`ISignatureService` ו-`SignatureService`)

**מיקום הקבצים:** `Services/ISignatureService.cs` ו-`Services/SignatureService.cs`

נפרק את הלוגיקה של `SignatureService` ל-3 תתי-בלוקים ברורים:

### תת-בלוק 2.1: אימות חתימה (`ValidateSignature`) וחישוב מלבן תוחם (`CalculateBoundingBox`)

```csharp
public SignatureValidationResult ValidateSignature(IReadOnlyList<DrawingStroke> strokes)
{
    if (strokes is null || strokes.Count == 0)
        return new SignatureValidationResult(false, "משטח החתימה ריק — אנא חתמו לפני השמירה.", 0, RectF.Zero);

    int totalPoints = strokes.Sum(s => s.Points.Count);
    RectF bounds = CalculateBoundingBox(strokes);

    if (totalPoints < MinRequiredPoints)
        return new SignatureValidationResult(false, $"החתימה קצרה מדי ({totalPoints} נקודות מתוך {MinRequiredPoints} נדרשות).", totalPoints, bounds);

    if (bounds.Width < MinRequiredWidth)
        return new SignatureValidationResult(false, "החתימה צרה מדי — אנא חתמו בצורה ברורה לרוחב הקו.", totalPoints, bounds);

    return new SignatureValidationResult(true, $"חתימה תקינה! ({strokes.Count} משיכות, {totalPoints} נקודות).", totalPoints, bounds);
}
```

### תת-בלוק 2.2: ייצוא וקטורי ל-SVG ושמירה אסינכרונית לקובץ

```csharp
public string ExportSignatureSvg(IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight)
{
    var inv = CultureInfo.InvariantCulture;
    var sb = new StringBuilder();
    sb.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {canvasWidth.ToString("0.##", inv)} {canvasHeight.ToString("0.##", inv)}\">");

    foreach (var stroke in strokes)
    {
        if (stroke.Points.Count == 0) continue;
        var d = new StringBuilder();
        PointF first = stroke.Points[0];
        d.Append($"M {first.X.ToString("0.##", inv)} {first.Y.ToString("0.##", inv)}");
        for (int i = 1; i < stroke.Points.Count; i++)
            d.Append($" L {stroke.Points[i].X.ToString("0.##", inv)} {stroke.Points[i].Y.ToString("0.##", inv)}");

        sb.AppendLine($"  <path d=\"{d}\" fill=\"none\" stroke=\"{stroke.StrokeColor.ToHex()}\" stroke-width=\"{stroke.StrokeSize.ToString("0.##", inv)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\" />");
    }

    sb.AppendLine("</svg>");
    return sb.ToString();
}
```

> [!IMPORTANT]
> **שיקול עיצובי חשוב — למה השתמשנו ב-`CultureInfo.InvariantCulture` וב-`StringBuilder`?**
> - במדינות מסוימות הנקודה העשרונית מוצגת כפסיק (`12,5` במקום `12.5`), מה ששובר קבצי `SVG`/`JSON`. שימוש ב-`CultureInfo.InvariantCulture` מבטיח תמיד נקודה עשרונית תקנית (`12.5`).
> - שרשור מחרוזות בתוך לולאה עם `+` יוצר עשרות עותקים מיותרים בזיכרון. `StringBuilder` בונה את הטקסט ביעילות במאגר אחד.

### טבלת פעולות — `SignatureService`

| פעולה | ערך החזרה | תפקיד |
| :--- | :--- | :--- |
| `ValidateSignature` | `SignatureValidationResult` | בודקת שלחתימה יש לפחות 12 נקודות ורוחב 40px כדי למנוע לחיצה אקראית. |
| `CalculateBoundingBox` | `RectF` | מוצאת `minX, minY, maxX, maxY` ומחזירה מלבן תוחם מדויק. |
| `ExportSignatureSvg` | `string` | ממירה את המשיכות לתקן SVG (מתאים לשמירה במסד נתונים או שליחה לשרת). |
| `SaveSignatureSvgAsync` | `Task<string>` | מנקה תווים אסורים משם החותם ושומרת את הקובץ אסינכרונית ב-`FileSystem.AppDataDirectory`. |

---

## 4. צעד 3 — ה-ViewModel (`SignatureViewModel`) ומחלקת הציור (`SignatureDrawable`)

### תת-בלוק 3.1: מחזור חיי מגע ו-Tuple Deconstruction ב-`SignatureViewModel.cs`

```csharp
public void BeginStroke(PointF point)
{
    _activeStroke = new DrawingStroke(SelectedColor, BrushSize, point);
    _strokes.Add(_activeStroke);
    NotifyStrokesChanged();
}

public void ExtendStroke(PointF point)
{
    if (_activeStroke is null) return;
    if (_activeStroke.TryAddPoint(point))
        NotifyStrokesChanged();
}

public void EndStroke()
{
    _activeStroke = null;
    StatusMessage = _signatureService.ValidateSignature(_strokes).Message;
}

private void SelectColor(string? colorKey)
{
    (SelectedColor, SelectedColorName) = colorKey switch
    {
        "black" => (Color.FromArgb("#0F172A"), "שחור קלאסי"),
        "red"   => (Color.FromArgb("#DC2626"), "אדום הדגשה"),
        "green" => (Color.FromArgb("#15803D"), "ירוק אמרלד"),
        _       => (Color.FromArgb("#1E3A8A"), "כחול דיו")
    };
    OnPropertyChanged(nameof(MetricsText));
}
```

> [!NOTE]
> **הסבר מנגנון שפה — Tuple + `switch` Expression:**
> השורה `(SelectedColor, SelectedColorName) = colorKey switch { ... };` משתמשת בשני כלים של C# מודרני:
> 1. **Tuple (זוג ערכים):** מאפשר להחזיר ולהציב **שני ערכים בו-זמנית** (הצבע + שמו בעברית) בלי להגדיר מחלקת עזר מיוחדת.
> 2. **`switch` Expression:** קצר ובטוח יותר מ-`switch` מסורתי עם `break`, כאשר `_` משמש כברירת המחדל (`default`).

### תת-בלוק 3.2: ציור הקו המקווקו והמשיכות ב-`Controls/SignatureDrawable.cs`

```csharp
// קו מנחה מקווקו בתחתית המשטח
float baselineY = dirtyRect.Height * 0.78f;
canvas.SaveState();
canvas.StrokeColor = Color.FromArgb("#CBD5E1");
canvas.StrokeSize = 1.5f;
canvas.StrokeDashPattern = [6f, 4f]; // 6px קו, 4px רווח
canvas.DrawLine(20f, baselineY, dirtyRect.Width - 20f, baselineY);
canvas.RestoreState();

// ציור כל משיכה באמצעות PathF חלק
canvas.StrokeLineCap = LineCap.Round;
canvas.StrokeLineJoin = LineJoin.Round;

foreach (var stroke in _viewModel.Strokes)
{
    if (stroke.Points.Count == 1)
    {
        canvas.FillColor = stroke.StrokeColor;
        canvas.FillCircle(stroke.Points[0], stroke.StrokeSize / 2f);
        continue;
    }

    var path = new PathF();
    path.MoveTo(stroke.Points[0]);
    for (int i = 1; i < stroke.Points.Count; i++)
        path.LineTo(stroke.Points[i]);

    canvas.StrokeColor = stroke.StrokeColor;
    canvas.StrokeSize = stroke.StrokeSize;
    canvas.DrawPath(path);
}
```

---

## 5. צעד 4 — דף התצוגה `SignaturePage.xaml` וחיבור אירועי המגע

ב-`SignaturePage.xaml` מחברים את 3 אירועי המגע של `GraphicsView` (וזוכרים `FlowDirection="LeftToRight"`):

```xml
<GraphicsView x:Name="SignatureCanvas"
              AutomationId="SignatureCanvas"
              FlowDirection="LeftToRight"
              StartInteraction="OnStartInteraction"
              DragInteraction="OnDragInteraction"
              EndInteraction="OnEndInteraction"
              HorizontalOptions="Fill"
              VerticalOptions="Fill" />
```

וב-`SignaturePage.xaml.cs` מעבירים רק `PointF` טהור אל ה-ViewModel:

```csharp
private void OnStartInteraction(object? sender, TouchEventArgs e)
{
    if (e.Touches.Length > 0) _viewModel.BeginStroke(e.Touches[0]);
}

private void OnDragInteraction(object? sender, TouchEventArgs e)
{
    if (e.Touches.Length > 0) _viewModel.ExtendStroke(e.Touches[0]);
}

private void OnEndInteraction(object? sender, TouchEventArgs e) => _viewModel.EndStroke();
```

---

## 6. צעד 5 — עדכון קבצים קיימים: DI Extensions ו-`AppShell.xaml`

### א. תוספת לקובץ הקיים `Extensions/MauiBuilderExtensions.cs`

```csharp
public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    builder.Services.AddSingleton<IShapePaletteService, ShapePaletteService>();
    builder.Services.AddSingleton<ISignatureService, SignatureService>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesViewModel>();
    builder.Services.AddTransient<SignatureViewModel>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesPage>();
    builder.Services.AddTransient<SignaturePage>(); // [+]
    return builder;
}
```

### ב. תוספת לקובץ הקיים `AppShell.xaml`

```xml
    <FlyoutItem Title="שלב 1: צורות בסיסיות" Route="BasicShapesFlyout">
        <ShellContent Title="צורות בסיסיות"
                      ContentTemplate="{DataTemplate views:BasicShapesPage}"
                      Route="BasicShapesPage" />
    </FlyoutItem>

    <FlyoutItem Title="שלב 2: ציור וחתימה דיגיטלית" Route="SignatureFlyout"> <!-- [+] -->
        <ShellContent Title="חתימה דיגיטלית" <!-- [+] -->
                      ContentTemplate="{DataTemplate views:SignaturePage}" <!-- [+] -->
                      Route="SignaturePage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
```

---

## 7. תוצאה חיה על אמולטור Android ובדיקות יחידה (`SignatureTests.cs`)

![מסך החתימה הדיגיטלית לאחר ציור — 2 משיכות, 40 נקודות, אימות תקין וכפתורי הפעולה פעילים](../Images/Signature-signed-live.png)

### בדיקות יחידה שנוספו (`SignatureTests.cs`)
- `ValidateSignature_WhenEmpty_ReturnsInvalid` ו-`ValidateSignature_WhenTooShortTap_ReturnsInvalid`: מוודאות דחיית חתימה ריקה או נגיעה קצרה מדי.
- `ValidateSignature_WhenWideAndDetailed_ReturnsValidAndBoundingBox`: מוודאת אישור חתימה וחישוב מדויק של רוחב ה-`BoundingBox`.
- `ExportSignatureSvg_GeneratesValidSvgPathMarkup`: מוודאת יצירת תגיות `<svg>` ו-`<path>` תקינות.
- `SignatureViewModel_UndoAndClear_ToggleCanExecuteProperly` ו-`SaveSignatureAsync_CallsServiceWhenValid`: מוודאות `CanExecute` ושמירה אסינכרונית עם `FakeSignatureService`.
