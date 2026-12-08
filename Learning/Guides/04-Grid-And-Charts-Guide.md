# שלב 4: לוח משבצות אינטראקטיבי (Grid Game) וגרף עמודות דינמי על Canvas

> [!NOTE]
> **Branch תואם בפרויקט:** `04-grid-board-and-charts` (מצטבר על גבי שלבים 1, 2 ו-3)
>
> **מטרת השלב:** לבנות מסך אחד המשלב **שני משטחי `GraphicsView` מסונכרנים**:
> 1. **לוח משחק משבצות (`3x3` איקס-עיגול)** — מיפוי נקודת מגע `PointF` לתא `(Row, Col)` וזיהוי ניצחון/תיקו.
> 2. **גרף עמודות חי (`Bar Chart`)** — ציור תרשים סטטיסטי מותאם אישית של ניצחונות `X`, ניצחונות `O` ותוצאות תיקו, בלי חבילות גרפים חיצוניות!

![מסך שלב 4 על אמולטור Android — לוח איקס-עיגול 3x3 אינטראקטיבי מעל גרף עמודות סטטיסטי חי](../Images/GridAndCharts-live.png)

---

## 1. מי נגד מי בשלב 4? איך שני משטחי Canvas עובדים יחד?

שימו לב לרעיון הארכיטקטוני החשוב בשלב זה: בדף `GridAndChartsPage.xaml` יש **שני פקדי `GraphicsView` נפרדים** (`GridBoardCanvas` למעלה ו-`StatsChartCanvas` למטה), אבל שניהם קוראים נתונים מאותו `GridAndChartsViewModel` יחיד!
בכל פעם שהמשתמש נוגע במשבצת בלוח ומתרחש מהלך (או ניצחון), ה-ViewModel מרים פעם אחת את `RedrawRequested` — והדף מפעיל `Invalidate()` על **שני** משטחי הציור יחד! כך הגרף מתעדכן בזמן אמת מיד עם הניצחון.

![תרשים זרימה שלב 4 — לחיצה בלוח 3×3 ← מנוע משחק וסטטיסטיקה ← רענון שני Canvas יחד](../Images/04-Grid-Charts-Sequence-Flow-overview.png)

### מפת המחלקות החדשות בשלב 4 — מי אחראי על מה?

| מחלקה / קובץ | שכבה (תיקייה) | מה היא מייצגת ולמה צריך אותה? | עם מי היא עובדת? |
| :--- | :--- | :--- | :--- |
| **`BarChartEntry`** | `Models/` | **`record` לעמודה אחת בגרף** (`Label`, `Value`, `BarColor`). מפריד את נתוני הגרף מדרך הציור שלו. | נבנה ב-`GridGameService` ומצויר ב-`StatsBarChartDrawable`. |
| **`GridMoveResult`** | `Models/` | **`record` לתוצאת מהלך בלוח**: האם המהלך חוקי (`Accepted`), מי ניצח (`Winner`), האם תיקו (`IsDraw`) ומהם שלושת התאים המנצחים (`WinningLine`). | מוחזר מ-`GridGameService.PlayMove`. |
| **`IGridGameService` / `GridGameService`** | `Services/` | **מנוע הלוח והסטטיסטיקה:** מחזיק את המערך הדו-ממדי `char[3,3]`, ממיר `PointF -> (Row, Col)` (`MapPointToCell`), בודק 8 שורות ניצחון, ובונה את נתוני הגרף. | מוזרק ל-`GridAndChartsViewModel` דרך DI. |
| **`GridAndChartsViewModel`** | `ViewModels/` | **מנהל המסך:** מתרגם לחיצה על הלוח למהלך בשירות, מעדכן הודעות סטטוס ופקודות `NewRound` / `ResetStats`, ומרים `RedrawRequested`. | מקשר בין `GridGameService` לבין שני ה-Drawables. |
| **`GridBoardDrawable`** | `Controls/` | **צייר הלוח (`IDrawable`):** מצייר ריבוע ממורכז (`LastBoardBounds`), רשת `3x3`, סימני `X`/`O` וקו ניצחון ירוק. | מחובר ל-`GridBoardCanvas.Drawable`. |
| **`StatsBarChartDrawable`** | `Controls/` | **צייר הגרף (`IDrawable`):** מצייר ציר בסיס, קו אמצע, עמודות מעוגלות בגובה יחסי ומספרים מעל כל עמודה. | מחובר ל-`StatsChartCanvas.Drawable`. |
| **`GridAndChartsPage`** | `Views/` | **המסך:** מציג את שני פקדי ה-`GraphicsView`, מעביר מגע מהלוח אל ה-ViewModel ומרענן את שניהם יחד (`InvalidateBoth()`). | מקבל `GridAndChartsViewModel` ב-DI. |

---

## 2. צעד 1 — המודלים `BarChartEntry` ו-`GridMoveResult`

**מיקום הקבצים:** `Models/BarChartEntry.cs` ו-`Models/GridMoveResult.cs`

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

public record BarChartEntry(string Label, int Value, Color BarColor);
```

```csharp
namespace CanvasAndGraphicSample.Models;

public record GridMoveResult(
    bool Accepted,
    char? Winner,
    bool IsDraw,
    (int Row, int Col)[]? WinningLine);
```

> [!IMPORTANT]
> **שיקול עיצובי — למה Named Tuple `(int Row, int Col)`?**
> במקום להגדיר מחלקה שלמה רק בשביל זוג מספרים שלמים, **Named Tuple** מאפשר לכתוב `cell.Row` ו-`cell.Col` בצורה קריאה וברורה. הסימן `?` ב-`(int Row, int Col)?` מאפשר להחזיר `null` כשהמשתמש לחץ **מחוץ** ללוח.

---

## 3. צעד 2 — מנוע הלוח ומיפוי המגע (`GridGameService`)

**מיקום הקבצים:** `Services/IGridGameService.cs` ו-`Services/GridGameService.cs`

### טבלת תכונות ופעולות — `GridGameService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `_board` | `char[,]` | מערך דו-ממדי `3x3` השומר `'X'`, `'O'` או `'\0'` (תא ריק). |
| `MapPointToCell` | `(int Row, int Col)?` | ממירה קואורדינטת מגע (`PointF`) לאינדקס שורה ועמודה. |
| `PlayMove(row, col)` | `GridMoveResult` | מבצעת מהלך, בודקת ניצחון/תיקו ומעדכנת מוני סטטיסטיקה. |
| `BuildChartEntries()` | `IReadOnlyList<BarChartEntry>` | מחזירה 3 עמודות (`X Wins`, `O Wins`, `Draws`) לציור בגרף. |

### תת-בלוק 2.1: הנוסחה להמרת נקודת מגע `PointF` לתא `(Row, Col)`

```csharp
public (int Row, int Col)? MapPointToCell(PointF touchPoint, RectF boardBounds, int gridSize = 3)
{
    if (boardBounds.Width <= 0 || boardBounds.Height <= 0 || gridSize <= 0)
        return null;

    if (!boardBounds.Contains(touchPoint))
        return null;

    float cellWidth = boardBounds.Width / gridSize;
    float cellHeight = boardBounds.Height / gridSize;

    int col = Math.Clamp((int)((touchPoint.X - boardBounds.X) / cellWidth), 0, gridSize - 1);
    int row = Math.Clamp((int)((touchPoint.Y - boardBounds.Y) / cellHeight), 0, gridSize - 1);

    return (row, col);
}
```

> [!NOTE]
> **הסבר הנוסחה צעד-אחר-צעד:**
> 1. בודקים `boardBounds.Contains(touchPoint)` — אם הלחיצה הייתה בשוליים מחוץ לריבוע הלוח, מחזירים `null`.
> 2. מחסרים את תחילת הלוח (`touchPoint.X - boardBounds.X`) ומחלקים ברוחב משבצת אחת (`cellWidth`).
> 3. המרה ל-`int` נותנת ישירות אינדקס `0`, `1` או `2`, ו-`Math.Clamp` מגן מפני חריגת אינדקס בלחיצה בדיוק על הקצה.

### תת-בלוק 2.2: ביצוע מהלך (`PlayMove`) וזיהוי ניצחון/תיקו

```csharp
public GridMoveResult PlayMove(int row, int col)
{
    if (IsRoundOver || row < 0 || row >= GridSize || col < 0 || col >= GridSize)
        return new GridMoveResult(false, null, false, WinningLine);

    if (_board[row, col] != '\0')
        return new GridMoveResult(false, null, false, WinningLine);

    char player = CurrentTurn;
    _board[row, col] = player;
    MoveCount++;

    foreach (var line in WinLines)
    {
        if (_board[line[0].Row, line[0].Col] == player &&
            _board[line[1].Row, line[1].Col] == player &&
            _board[line[2].Row, line[2].Col] == player)
        {
            IsRoundOver = true;
            WinningLine = line;
            if (player == 'X') XWins++; else OWins++;
            return new GridMoveResult(true, player, false, line);
        }
    }

    if (MoveCount == GridSize * GridSize)
    {
        IsRoundOver = true;
        Draws++;
        return new GridMoveResult(true, null, true, null);
    }

    CurrentTurn = player == 'X' ? 'O' : 'X';
    return new GridMoveResult(true, null, false, null);
}
```

---

## 4. צעד 3 — שני רכיבי ה-`IDrawable`: הלוח והגרף

### א. ציור קו הניצחון ב-`Controls/GridBoardDrawable.cs`

```csharp
if (_viewModel.WinningLine is { Length: 3 } win)
{
    var start = win[0];
    var end = win[2];
    float sx = left + (start.Col + 0.5f) * cell;
    float sy = top + (start.Row + 0.5f) * cell;
    float ex = left + (end.Col + 0.5f) * cell;
    float ey = top + (end.Row + 0.5f) * cell;

    canvas.StrokeColor = Color.FromArgb("#16A34A");
    canvas.StrokeSize = 8f;
    canvas.DrawLine(sx, sy, ex, ey);
}
```

> [!NOTE]
> **מנגנון שפה — Pattern Matching `is { Length: 3 } win`:**
> בודק בשורה אחת שהמערך אינו `null`, שאורכו `3`, ושומר אותו במשתנה מקומי `win`.

### ב. ציור עמודות יחסיות ב-`Controls/StatsBarChartDrawable.cs`

```csharp
int maxValue = Math.Max(3, entries.Max(e => e.Value));
float slotWidth = chartWidth / entries.Count;
float barWidth = Math.Min(56f, slotWidth * 0.55f);

for (int i = 0; i < entries.Count; i++)
{
    var entry = entries[i];
    float ratio = (float)entry.Value / maxValue;
    float barHeight = Math.Max(4f, ratio * chartHeight);
    float barX = leftPad + (i * slotWidth) + (slotWidth - barWidth) / 2f;
    float barY = topPad + chartHeight - barHeight;

    canvas.FillColor = entry.BarColor;
    canvas.FillRoundedRectangle(barX, barY, barWidth, barHeight, 6f);
}
```

> [!TIP]
> **למה `barY = topPad + chartHeight - barHeight`?**
> כי ציר ה-`Y` גדל **כלפי מטה**! עמודה שצומחת כלפי מעלה מקו הבסיס מתחילה ב-`Y` קטן יותר ונמתחת כלפי מטה בגובה `barHeight`.

---

## 5. צעד 4 — עדכון קבצים קיימים: DI Extensions ו-`AppShell.xaml`

### א. תוספת ל-`Extensions/MauiBuilderExtensions.cs`

```csharp
public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    builder.Services.AddSingleton<IShapePaletteService, ShapePaletteService>();
    builder.Services.AddSingleton<ISignatureService, SignatureService>();
    builder.Services.AddTransient<IGameEngineService, GameEngineService>();
    builder.Services.AddSingleton<IGridGameService, GridGameService>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesViewModel>();
    builder.Services.AddTransient<SignatureViewModel>();
    builder.Services.AddTransient<GameViewModel>();
    builder.Services.AddTransient<GridAndChartsViewModel>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesPage>();
    builder.Services.AddTransient<SignaturePage>();
    builder.Services.AddTransient<GamePage>();
    builder.Services.AddTransient<GridAndChartsPage>(); // [+]
    return builder;
}
```

### ב. תוספת ל-`AppShell.xaml`

```xml
    <FlyoutItem Title="שלב 4: לוח משבצות וגרפים" Route="GridAndChartsFlyout"> <!-- [+] -->
        <ShellContent Title="לוח משבצות וגרפים" <!-- [+] -->
                      ContentTemplate="{DataTemplate views:GridAndChartsPage}" <!-- [+] -->
                      Route="GridAndChartsPage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
```

---

## 6. בדיקות יחידה שנוספו (`GridAndChartsTests.cs`)

- `MapPointToCell_InsideBoard_ReturnsExpectedRowAndColumn` ו-`MapPointToCell_OutsideBoard_ReturnsNull`: מוודאות מיפוי מדויק של 4 נקודות ודחיית לחיצה מחוץ ללוח.
- `PlayMove_WhenXCompletesTopRow_DetectsWinnerAndUpdatesChart` ו-`PlayMove_WhenBoardFullWithoutWinner_DetectsDraw`: מוודאות זיהוי ניצחון, תיקו ועדכון הגרף.
- `GridAndChartsViewModel_CommandsUpdateCanExecuteAfterMoves`: מוודאת את מצב `CanExecute` של הכפתורים.
