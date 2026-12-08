# שלב 2: אינטראקציית מגע, ציור חופשי וחתימה דיגיטלית

> [!NOTE]
> **Branch תואם בפרויקט:** `02-touch-drawing-and-signature` (מצטבר על גבי שלב 1)
>
> **מטרת השלב:** להפוך את ה-`GraphicsView` ממשטח תצוגה סטטי ל**לוח מגע אינטראקטיבי** שקולט גרירת אצבע בזמן אמת, שומר משיכות עט, מאמת חתימה דיגיטלית ומייצא אותה לקובץ וקטורי (`SVG`).

![מסך החתימה הדיגיטלית לפני חתימה — כפתורי בטל קו, נקה ושמור נעולים באמצעות CanExecute](../Images/Signature-live.png)

---

## 1. מי נגד מי בשלב 2? איך מגע אצבע הופך לחתימה על המסך?

בשלב 1 ציירנו צורות קבועות. בשלב 2 המשתמש **מצייר בעצמו באצבע**. פקד ה-`GraphicsView` מספק לנו שלושה אירועי מגע מובנים:
1. **`StartInteraction`** — מופעל ברגע שהאצבע **נוגעת** במסך (מתחילים משיכת עט חדשה).
2. **`DragInteraction`** — מופעל עשרות פעמים בשנייה בזמן שהאצבע **נגררת** על המסך (מוסיפים עוד ועוד נקודות `PointF` למשיכה הפעילה).
3. **`EndInteraction`** — מופעל ברגע שהאצבע **מתרוממת** מהמסך (מסיימים את המשיכה ומפעילים אימות לחתימה).

### מפת המחלקות החדשות בשלב 2 — מי אחראי על מה?

| מחלקה / קובץ | שכבה (תיקייה) | מה היא מייצגת ולמה צריך אותה? | עם מי היא עובדת? |
| :--- | :--- | :--- | :--- |
| **`DrawingStroke`** | `Models/` | **משיכת עט רציפה אחת** (מנגיעה ועד הרמת אצבע). שומרת את רשימת הנקודות (`List<PointF>`), הצבע והעובי שנבחרו בזמן הציור — כדי ששינוי צבע בהמשך לא יצבע קווים שכבר צוירו! | נוצרת ומנוהלת ב-`SignatureViewModel`, מצוירת ב-`SignatureDrawable`. |
| **`SignatureValidationResult`** | `Models/` | **דוח בדיקת תקינות (`record`)**: האם החתימה תקינה (`IsValid`), הודעה למשתמש, מספר נקודות ומלבן תוחם (`BoundingBox`). | מוחזרת מ-`SignatureService.ValidateSignature`. |
| **`ISignatureService` / `SignatureService`** | `Services/` | **מנוע האימות והייצוא:** בודק שהחתימה אינה סתם נקודה קצרה, מחשב מלבן תוחם (`RectF`), וממיר את המשיכות לקובץ `SVG` לשמירה. | מוזרק ל-`SignatureViewModel` דרך DI. |
| **`SignatureViewModel`** | `ViewModels/` | **מנהל מצב לוח החתימה:** מחזיק את אוסף המשיכות (`Strokes`), צבע/עובי עט, שם החותם, ופקודות `Undo` / `Clear` / `Save` עם `CanExecute`. | מקבל נקודות `PointF` מהדף ומבקש `RedrawRequested`. |
| **`SignatureDrawable`** | `Controls/` | **הצייר (`IDrawable`):** מצייר רקע לבן, קו חתימה מקווקו, ואז עובר בלולאה על כל `DrawingStroke` ומצייר אותו כ-`PathF` חלק. | מחובר ל-`SignatureCanvas.Drawable`. |
| **`SignaturePage`** | `Views/` | **המסך:** מאזין ל-`StartInteraction`/`DragInteraction`/`EndInteraction` ומעביר רק `PointF` טהור אל ה-ViewModel. | מקבל `SignatureViewModel` ב-DI. |

![תרשים זרימה שלב 2 — מגע אצבע ← שמירת משיכות ואימות ← ציור PathF וייצוא SVG](../Images/02-Signature-Sequence-Flow-overview.png)

> [!TIP]
> **תזרים עבודה מלא בזמן גרירת אצבע:**
> 1. המשתמש מניח אצבע על `SignatureCanvas` -> מופעל `OnStartInteraction` ב-`SignaturePage.xaml.cs`.
> 2. הדף שולח את קואורדינטת האצבע `e.Touches[0]` (`PointF`) אל `_viewModel.BeginStroke(point)`.
> 3. ה-`ViewModel` יוצר אובייקט `DrawingStroke` חדש, מוסיף אותו לרשימת `_strokes`, ומרים `RedrawRequested`.
> 4. הדף קורא ל-`SignatureCanvas.Invalidate()` -> `SignatureDrawable.Draw` מצייר מחדש את כל המשיכות!
> 5. בזמן הגרירה (`OnDragInteraction`) אותו מעגל חוזר בכל תזוזה של האצבע, עד להרמת האצבע (`OnEndInteraction`) שבה `SignatureService.ValidateSignature` בודק אם החתימה תקינה.

---

## 2. צעד 1 — יצירת המודלים `DrawingStroke` ו-`SignatureValidationResult`

### א. מה זה `DrawingStroke`? (`Models/DrawingStroke.cs`)

למה לא שומרים את כל הנקודות של המסך ברשימה אחת גדולה `List<PointF>`?
כי אם המשתמש מרים את האצבע ומתחיל אות חדשה, רשימה אחת הייתה **מחברת בקו ישר** בין סוף האות הראשונה לתחילת האות השנייה! לכן כל משיכת אצבע מקבלת אובייקט `DrawingStroke` משלה עם הצבע והעובי שלה:

#### טבלת תכונות ופעולות — `DrawingStroke`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `StrokeColor` / `StrokeSize` | `Color` / `float` | נשמרים בזמן יצירת המשיכה כך ששינוי צבע בהמשך משפיע רק על קווים חדשים. |
| `Points` | `IReadOnlyList<PointF>` | אוסף הנקודות המרכיבות את הקו (לקריאה בלבד). |
| `TryAddPoint(PointF)` | `bool` | מסננת נקודות שצמודות מדי (פחות מ-`1.5px`) כדי לשמור על ביצועים חלקים. |

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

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

> [!NOTE]
> **מנגנוני שפה ומתמטיקה:**
> - `_points[^1]` (אינדקס מהסוף) שולף את האיבר האחרון ברשימה.
> - השוואת מרחק בריבוע `(dx*dx + dy*dy) < d*d` נותנת את אותה תוצאה כמו `Math.Sqrt` אך מהירה בהרבה למעבד.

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

**תפקיד המחלקה (`Services/SignatureService.cs`):** לרכז את כל הלוגיקה העסקית והחישובית של חתימה דיגיטלית — בדיקת תקינות (למנוע לחיצה אקראית), חישוב מלבן תוחם (`BoundingBox`), וייצוא לקובץ וקטורי (`SVG`) שניתן לשמור או לשלוח לשרת.

### תת-בלוק 2.1: אימות חתימה (`ValidateSignature`)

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

### תת-בלוק 2.2: ייצוא וקטורי ל-SVG (`ExportSignatureSvg`)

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
> **למה `CultureInfo.InvariantCulture` ו-`StringBuilder`?**
> `InvariantCulture` מבטיח שהנקודה העשרונית תהיה תמיד `.` (ולא פסיק `,` שמשבש SVG), ו-`StringBuilder` מונע יצירת עשרות מחרוזות זמניות בזיכרון בתוך לולאה.

### טבלת פעולות — `SignatureService`

| פעולה | ערך החזרה | תפקיד |
| :--- | :--- | :--- |
| `ValidateSignature` | `SignatureValidationResult` | דורשת לפחות 12 נקודות ורוחב 40px. |
| `CalculateBoundingBox` | `RectF` | מחשבת את המלבן הקטן ביותר התוחם את כל נקודות החתימה. |
| `ExportSignatureSvg` | `string` | בונה מחרוזת SVG וקטורית מהמשיכות. |
| `SaveSignatureSvgAsync` | `Task<string>` | שומרת את ה-SVG לקובץ ב-`FileSystem.AppDataDirectory`. |

---

## 4. צעד 3 — ה-ViewModel (`SignatureViewModel`) ומחלקת הציור (`SignatureDrawable`)

### תת-בלוק 3.1: ניהול משיכות ובחירת צבע ב-`SignatureViewModel.cs`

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
> **מנגנון שפה — Tuple + `switch` Expression:**
> השורה `(SelectedColor, SelectedColorName) = colorKey switch { ... };` מעדכנת **שתי תכונות בו-זמנית** (צבע + שם בעברית) בצורה קצרה, נקייה ובטוחה.

### תת-בלוק 3.2: ציור הקו המקווקו והמשיכות ב-`Controls/SignatureDrawable.cs`

```csharp
float baselineY = dirtyRect.Height * 0.78f;
canvas.SaveState();
canvas.StrokeColor = Color.FromArgb("#CBD5E1");
canvas.StrokeSize = 1.5f;
canvas.StrokeDashPattern = [6f, 4f]; // 6px קו, 4px רווח
canvas.DrawLine(20f, baselineY, dirtyRect.Width - 20f, baselineY);
canvas.RestoreState();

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

## 5. צעד 4 — חיבור אירועי המגע ב-`SignaturePage` ועדכון DI / Flyout

### א. חיבור האירועים ב-`Views/SignaturePage.xaml` ו-`SignaturePage.xaml.cs`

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

### ב. תוספת לקובץ הקיים `Extensions/MauiBuilderExtensions.cs`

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

### ג. תוספת לקובץ הקיים `AppShell.xaml`

```xml
    <FlyoutItem Title="שלב 2: ציור וחתימה דיגיטלית" Route="SignatureFlyout"> <!-- [+] -->
        <ShellContent Title="חתימה דיגיטלית" <!-- [+] -->
                      ContentTemplate="{DataTemplate views:SignaturePage}" <!-- [+] -->
                      Route="SignaturePage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
```

---

## 6. תוצאה חיה ובדיקות יחידה (`SignatureTests.cs`)

![מסך החתימה הדיגיטלית לאחר ציור — 2 משיכות, 40 נקודות, אימות תקין וכפתורי הפעולה פעילים](../Images/Signature-signed-live.png)

- `ValidateSignature_WhenEmpty_ReturnsInvalid` ו-`ValidateSignature_WhenTooShortTap_ReturnsInvalid`: מוודאות דחיית חתימה ריקה או נגיעה קצרה.
- `ValidateSignature_WhenWideAndDetailed_ReturnsValidAndBoundingBox`: מוודאת אישור חתימה וחישוב רוחב `BoundingBox`.
- `ExportSignatureSvg_GeneratesValidSvgPathMarkup` ו-`SaveSignatureAsync_CallsServiceWhenValid`: מוודאות ייצוא SVG ושמירה אסינכרונית עם `FakeSignatureService`.
