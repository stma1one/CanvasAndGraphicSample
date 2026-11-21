# שלב 4: לוח משבצות אינטראקטיבי (Grid Game) וגרף עמודות דינמי על Canvas

> [!NOTE]
> **Branch תואם בפרויקט:** `04-grid-board-and-charts` (מצטבר על גבי שלבים 1, 2 ו-3)
>
> **מטרת השלב:** ללמוד שתי יכולות מבוקשות מאוד בפרויקטי בגרות:
> 1. **מיפוי קואורדינטות מגע (`PointF`) לתא `(Row, Col)`** בלוח משבצות (`3x3` איקס-עיגול) כולל זיהוי ניצחון/תיקו וציור קו ניצחון.
> 2. **ציור גרף עמודות (Bar Chart) דינמי** על גבי `GraphicsView` נוסף באותו מסך — בלי צורך בחבילות גרפים חיצוניות!

![מסך שלב 4 על אמולטור Android — לוח איקס-עיגול 3x3 אינטראקטיבי מעל גרף עמודות סטטיסטי חי](../Images/GridAndCharts-live.png)

---

## 1. איך זה יעזור לפרויקט האישי שלך?

- **משחקי לוח וחשיבה (איקס-עיגול, ארבע בשורה, משחק הזיכרון, צוללות, סנייק, סודוקו):** כולם מבוססים על אותו אלגוריתם של חלוקת `RectF` לתאים והמרת נקודת מגע `PointF` לזוג אינדקסים `(Row, Col)`.
- **דשבורדים ודוחות חזותיים (הוצאות חודשיות, התקדמות אימונים, ציונים לפי מקצוע, צריכת קלוריות):** המחלקה `StatsBarChartDrawable` מראה כיצד לחשב גובה עמודה יחסי לערך המקסימלי (`value / maxValue * chartHeight`) ולצייר תרשים נקי ומקצועי.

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
> **שיקול עיצובי — למה השתמשנו ב-Named Tuple `(int Row, int Col)`?**
> במקום להגדיר מחלקה נפרדת רק בשביל זוג מספרים שלמים, **Named Tuple** מאפשר לכתוב `cell.Row` ו-`cell.Col` בצורה קריאה וברורה.
> בנוסף, הערך החוזר `(int Row, int Col)?` (עם סימן שאלה `?` — **Nullable Tuple**) מאפשר להחזיר `null` כאשר המשתמש לחץ **מחוץ** לגבולות הלוח!

---

## 3. צעד 2 — מנוע הלוח ומיפוי המגע (`IGridGameService` ו-`GridGameService`)

**מיקום הקבצים:** `Services/IGridGameService.cs` ו-`Services/GridGameService.cs`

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
> **הסבר הנוסחה צעד-אחר-צעד (מתמטיקה של לוח משבצות):**
> 1. קודם בודקים `boardBounds.Contains(touchPoint)` — אם המשתמש לחץ בשוליים מחוץ לריבוע הלוח, מחזירים `null`.
> 2. מחשבים את ההיסט היחסי מהפינה השמאלית העליונה של הלוח: `touchPoint.X - boardBounds.X`.
> 3. מחלקים ברוחב תא יחיד (`cellWidth`) וממירים ל-`int` (חילוק שלם) — זה נותן ישירות את מספר העמודה (`0`, `1` או `2`)!
> 4. עוטפים ב-`Math.Clamp(..., 0, gridSize - 1)` כדי שאפילו לחיצה בדיוק על הקו הימני ביותר לא תגרום ל-`IndexOutOfRangeException`.

### תת-בלוק 2.2: ביצוע מהלך, זיהוי ניצחון ובניית נתוני הגרף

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

### טבלת תכונות ופעולות — `GridGameService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `_board` | `char[,]` | מערך דו-ממדי `3x3` השומר `'X'`, `'O'` או `'\0'` (תא ריק). |
| `MapPointToCell` | `(int Row, int Col)?` | ממירה קואורדינטות מסך (`PointF`) לאינדקס שורה ועמודה בלוח. |
| `PlayMove(row, col)` | `GridMoveResult` | מניחה סימן בתא פנוי, בודקת 8 שורות ניצחון אפשריות ותיקו, ומעדכנת ניקוד. |
| `BuildChartEntries()` | `IReadOnlyList<BarChartEntry>` | מחזירה 3 עמודות (`X Wins`, `O Wins`, `Draws`) מוכנות לציור בגרף. |

---

## 4. צעד 3 — שני רכיבי ה-`IDrawable`: הלוח (`GridBoardDrawable`) והגרף (`StatsBarChartDrawable`)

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
> **הסבר מנגנון שפה — Pattern Matching `is { Length: 3 } win`:**
> תנאי זה מבצע שלוש בדיקות בשורה אחת קריאה: (1) `WinningLine` אינו `null`, (2) אורכו בדיוק `3`, ו-(3) שומר אותו במשתנה מקומי `win` לשימוש בטוח בתוך ה-`if`.

### ב. חישוב וציור עמודות יחסיות ב-`Controls/StatsBarChartDrawable.cs`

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
> זכרו שציר ה-`Y` ב-`ICanvas` גדל **כלפי מטה**! לכן עמודה שצומחת כלפי מעלה מקו הבסיס חייבת להתחיל ב-`Y` גבוה יותר (`bottom - barHeight`) ולהימתח כלפי מטה בגובה `barHeight`.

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

- `MapPointToCell_InsideBoard_ReturnsExpectedRowAndColumn`: בדיקת `Theory` על 4 נקודות שונות המוודאת מיפוי מדויק ל-`(0,0)`, `(1,1)`, `(2,2)` ו-`(0,2)`.
- `MapPointToCell_OutsideBoard_ReturnsNull`: מוודאת שלחיצה מחוץ לגבולות הלוח מחזירה `null`.
- `PlayMove_WhenXCompletesTopRow_DetectsWinnerAndUpdatesChart`: מוודאת זיהוי ניצחון, החזרת `WinningLine` ועדכון נתוני הגרף.
- `PlayMove_OnOccupiedCell_IsRejected` ו-`PlayMove_WhenBoardFullWithoutWinner_DetectsDraw`: מוודאות דחיית תא תפוס וזיהוי תיקו.
- `GridAndChartsViewModel_CommandsUpdateCanExecuteAfterMoves`: מוודאת את מצב `CanExecute` של כפתורי הסיבוב והאיפוס.
