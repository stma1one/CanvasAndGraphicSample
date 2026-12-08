# שלב 3: לולאת משחק (Game Loop), אנימציה וזיהוי התנגשויות על Canvas

> [!NOTE]
> **Branch תואם בפרויקט:** `03-game-loop-and-collisions` (מצטבר על גבי שלבים 1 ו-2)
>
> **מטרת השלב:** להבין איך בונים **משחק דו-ממדי חי** ("תפוס את הכוכבים") על `GraphicsView`, תוך הפרדה ברורה בין מנוע הפיזיקה (`GameEngineService`), ניהול המסך (`GameViewModel`), הטיימר (`IDispatcherTimer`) והציור (`GameCanvasDrawable`).

![מסך המשחק "תפוס את הכוכבים" בזמן ריצה על אמולטור Android — כוכבים, פצצה, מחבט שחקן ופס HUD](../Images/Game-live.png)

---

## 1. מי נגד מי בשלב 3? איך עובד משחק 2D על Canvas?

בניגוד למסך רגיל שמחכה ללחיצת כפתור, משחק דו-ממדי עובד כמו **סרט מצויר (Flipbook)**: טיימר (`IDispatcherTimer`) מתעורר כ-**50 פעמים בשנייה** (כל `20ms`), ובכל פעימה (פריים / `Tick`) מתרחשים בדיוק 3 צעדים:
1. **Input (קלט):** אם האצבע נעה על המסך — מיקום מחבט השחקן מתעדכן (`MovePlayerToX`).
2. **Update (פיזיקה והתנגשויות):** כל כוכב ופצצה יורדים למטה ב-`SpeedY` פיקסלים, ואנו בודקים האם מלבן השחקן חופף למלבן של אחד האובייקטים (`IntersectsWith`).
3. **Render (ציור מחדש):** קוראים ל-`GameCanvas.Invalidate()`, וה-`Drawable` מצייר את כל המסך מחדש במיקומים העדכניים.

![תרשים זרימה שלב 3 — לולאת משחק 50 FPS (Input → Update → Render)](../Images/03-Game-Loop-Sequence-Flow-overview.png)

### מפת המחלקות החדשות בשלב 3 — מי אחראי על מה?

| מחלקה / קובץ | שכבה (תיקייה) | מה היא מייצגת ולמה צריך אותה? | עם מי היא עובדת? |
| :--- | :--- | :--- | :--- |
| **`FallingItemKind`** | `Models/` | `enum` המבחין בין `Star` (כוכב: `+10` נקודות) ל-`Bomb` (פצצה: `-1` חיים). | משמש את `FallingItem`, `GameEngineService` ו-`GameCanvasDrawable`. |
| **`FallingItem`** | `Models/` | **`record` המייצג אובייקט נופל אחד** (`X`, `Y`, `Radius`, `SpeedY`, `Kind`) כולל הפעולה `GetBounds()` המחזירה את מלבן ההתנגשות (`RectF`). | נוצר ומתקדם ב-`GameEngineService`, מצויר ב-`GameCanvasDrawable`. |
| **`IGameEngineService` / `GameEngineService`** | `Services/` | **מנוע המשחק הטהור:** מחזיק את `PlayerRect`, רשימת האובייקטים, ניקוד, חיים, תזוזת שחקן וזיהוי התנגשויות. מנותק לחלוטין מה-UI ולכן קל לבדיקה ב-`xunit.v3`! | מוזרק ל-`GameViewModel` דרך DI. |
| **`GameViewModel`** | `ViewModels/` | **מנצח המשחק:** מקבל פעימות `Tick()`, מפעיל את המנוע, מעדכן את פס ה-HUD (`Score`, `Lives`, `HighScore`), ומנהל פקודות `Start` / `Pause` / `Reset`. | מקבל `IGameEngineService`, מתקשר עם `GamePage` דרך `RedrawRequested` ו-`RunningStateChanged`. |
| **`GameCanvasDrawable`** | `Controls/` | **הצייר (`IDrawable`):** מצייר שמי לילה, כוכבים (מצולע 5 קודקודים), פצצות, מחבט שחקן ומסך `GAME OVER`. | קורא נתונים מ-`GameViewModel`. |
| **`GamePage`** | `Views/` | **המסך והטיימר:** מפעיל/עוצר את `IDispatcherTimer` (`20ms`), מעביר גרירת אצבע ל-`MovePlayer` וקורא ל-`Invalidate()`. | מקבל `GameViewModel` ב-DI. |

---

## 2. צעד 1 — מודל האובייקט הנופל (`FallingItem` ו-`FallingItemKind`)

**מיקום הקבצים:** `Models/FallingItemKind.cs` ו-`Models/FallingItem.cs`

לכל אובייקט שנופל על המסך יש מרכז `(X, Y)`, רדיוס (`Radius`), מהירות נפילה (`SpeedY`) וסוג (`Kind`). כדי לבדוק התנגשות בצורה פשוטה ומהירה, הוספנו למודל את `GetBounds()` שמחזירה את המלבן העוטף אותו (**Hitbox**):

```csharp
namespace CanvasAndGraphicSample.Models;

public enum FallingItemKind { Star, Bomb }
```

```csharp
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

public record FallingItem(
    int Id,
    float X,
    float Y,
    float Radius,
    float SpeedY,
    FallingItemKind Kind)
{
    /// <summary>מחזירה את מלבן ההתנגשות (Hitbox) לצורך בדיקת AABB.</summary>
    public RectF GetBounds() => new(X - Radius, Y - Radius, Radius * 2f, Radius * 2f);
}
```

> [!IMPORTANT]
> **שיקול עיצובי — למה `record` עם ביטוי `with` במשחק?**
> בכל פריים אנו כותבים: `FallingItem moved = _items[i] with { Y = _items[i].Y + _items[i].SpeedY };`
> ביטוי `with` יוצר עותק חדש עם `Y` מעודכן ושומר את שאר התכונות זהות — עבודה עם אובייקטים בלתי-משתנים מונעת באגים של שינוי נתונים בזמן שה-`Canvas` מצייר את הפריים.

---

## 3. צעד 2 — מנוע המשחק הטהור (`GameEngineService`)

**מיקום הקבצים:** `Services/IGameEngineService.cs` ו-`Services/GameEngineService.cs`

**למה הפרדנו את מנוע המשחק מה-ViewModel?** כי כך לוגיקת המשחק (גבולות מסך, נפילה, התנגשויות, ניקוד ו-`Game Over`) יושבת במקום אחד נקי וניתן להריץ עליה בדיקות יחידה דטרמיניסטיות ללא צורך באמולטור או טיימר.

### טבלת תכונות ופעולות — `GameEngineService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `PlayerRect` | `RectF` | מיקום וגודל המחבט בתחתית המגרש. |
| `Items` | `IReadOnlyList<FallingItem>` | רשימת הכוכבים והפצצות הפעילים. |
| `Score` / `Lives` / `IsGameOver` | `int` / `int` / `bool` | ניקוד, חיים והאם המשחק הסתיים. |
| `MovePlayerToX(float)` | `void` | מזיזה את המחבט למרכז האצבע תוך הגבלה לגבולות המסך. |
| `SpawnItem(FallingItem?)` | `void` | מזמנת פריט אקראי (או פריט קבוע מראש עבור בדיקות יחידה). |
| `StepFrame()` | `void` | מקדמת פריים אחד, בודקת `RectF.IntersectsWith` ומנקה פריטים שיצאו מהמסך. |

### תת-בלוק 2.1: תזוזת שחקן וזימון אובייקטים

```csharp
public void MovePlayerToX(float targetCenterX)
{
    float desiredLeft = targetCenterX - (PlayerWidth / 2f);
    float clampedLeft = Math.Clamp(desiredLeft, 0f, Math.Max(0f, FieldWidth - PlayerWidth));
    PlayerRect = new RectF(clampedLeft, PlayerRect.Y, PlayerWidth, PlayerHeight);
}

public void SpawnItem(FallingItem? explicitItem = null)
{
    if (explicitItem is not null) { _items.Add(explicitItem); return; }

    float radius = 16f;
    float x = radius + (float)_random.NextDouble() * Math.Max(20f, FieldWidth - radius * 2f);
    float speed = 3.2f + (float)_random.NextDouble() * 2.8f + Math.Min(Score / 80f, 3f);
    FallingItemKind kind = _random.NextDouble() < 0.72 ? FallingItemKind.Star : FallingItemKind.Bomb;

    _items.Add(new FallingItem(_nextId++, x, -radius, radius, speed, kind));
}
```

### תת-בלוק 2.2: צעד פריים (`StepFrame`) וזיהוי התנגשויות AABB

```csharp
public void StepFrame()
{
    if (IsGameOver) return;

    for (int i = _items.Count - 1; i >= 0; i--)
    {
        FallingItem moved = _items[i] with { Y = _items[i].Y + _items[i].SpeedY };

        if (PlayerRect.IntersectsWith(moved.GetBounds()))
        {
            if (moved.Kind == FallingItemKind.Star) Score += 10;
            else Lives = Math.Max(0, Lives - 1);

            _items.RemoveAt(i);
            continue;
        }

        if (moved.Y - moved.Radius > FieldHeight)
        {
            _items.RemoveAt(i);
            continue;
        }

        _items[i] = moved;
    }
}
```

> [!WARNING]
> **למה הלולאה רצה מהסוף להתחלה (`i = _items.Count - 1; i >= 0; i--`)?**
> מחיקת איבר (`RemoveAt(i)`) תוך כדי ריצה קדימה מזיזה את האינדקסים וגורמת לדילוג על פריטים (וב-`foreach` אף זורקת שגיאת ריצה). ריצה לאחור מבטיחה מחיקה בטוחה.

---

## 4. צעד 3 — `GameViewModel`, טיימר ב-`GamePage` והציור ב-`GameCanvasDrawable`

### א. לולאת ה-`Tick()` ב-`ViewModels/GameViewModel.cs`

```csharp
public void Tick()
{
    if (!IsRunning) return;

    _tickCounter++;
    if (_tickCounter % SpawnIntervalTicks == 0)
        _engine.SpawnItem();

    _engine.StepFrame();

    if (_engine.Score > HighScore) HighScore = _engine.Score;

    if (_engine.IsGameOver)
    {
        IsRunning = false;
        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(StatusBanner));
        _startCommand.ChangeCanExecute();
    }

    NotifyHudAndRedraw();
}
```

### ב. ניהול `IDispatcherTimer` בטוח ב-`Views/GamePage.xaml.cs`

```csharp
protected override void OnAppearing()
{
    base.OnAppearing();
    _gameTimer = Dispatcher.CreateTimer();
    _gameTimer.Interval = TimeSpan.FromMilliseconds(20); // ~50 FPS
    _gameTimer.Tick += OnGameTimerTick;
    _viewModel.RedrawRequested += OnRedrawRequested;
    _viewModel.RunningStateChanged += OnRunningStateChanged;
    GameCanvas.Invalidate();
}

protected override void OnDisappearing()
{
    base.OnDisappearing();
    if (_gameTimer is not null)
    {
        _gameTimer.Stop();
        _gameTimer.Tick -= OnGameTimerTick;
        _gameTimer = null;
    }
    _viewModel.RedrawRequested -= OnRedrawRequested;
    _viewModel.RunningStateChanged -= OnRunningStateChanged;
}
```

> [!TIP]
> **למה `Dispatcher.CreateTimer()` ולא `System.Timers.Timer`?**
> `IDispatcherTimer` רץ ישירות על ה-**UI Thread**, ולכן בטוח לקרוא מתוכו ל-`GameCanvas.Invalidate()` ולעדכן `Binding`. עצירתו ב-`OnDisappearing` מונעת מהמשחק להמשיך לרוץ ברקע כשעוברים למסך אחר.

### ג. ציור כוכב 5 קודקודים ב-`Controls/GameCanvasDrawable.cs`

```csharp
private static void DrawStar(ICanvas canvas, float cx, float cy, float outerRadius)
{
    float innerRadius = outerRadius * 0.45f;
    var path = new PathF();

    for (int i = 0; i < 10; i++)
    {
        double angle = -Math.PI / 2.0 + i * (Math.PI / 5.0);
        float r = (i % 2 == 0) ? outerRadius : innerRadius;
        float px = cx + (float)(Math.Cos(angle) * r);
        float py = cy + (float)(Math.Sin(angle) * r);
        if (i == 0) path.MoveTo(px, py); else path.LineTo(px, py);
    }
    path.Close();

    canvas.FillColor = Color.FromArgb("#FACC15");
    canvas.FillPath(path);
}
```

---

## 5. צעד 4 — עדכון קבצים קיימים: DI Extensions ו-`AppShell.xaml`

### א. תוספת ל-`Extensions/MauiBuilderExtensions.cs`

```csharp
public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    builder.Services.AddSingleton<IShapePaletteService, ShapePaletteService>();
    builder.Services.AddSingleton<ISignatureService, SignatureService>();
    builder.Services.AddTransient<IGameEngineService, GameEngineService>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesViewModel>();
    builder.Services.AddTransient<SignatureViewModel>();
    builder.Services.AddTransient<GameViewModel>(); // [+]
    return builder;
}

public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<BasicShapesPage>();
    builder.Services.AddTransient<SignaturePage>();
    builder.Services.AddTransient<GamePage>(); // [+]
    return builder;
}
```

### ב. תוספת ל-`AppShell.xaml`

```xml
    <FlyoutItem Title="שלב 3: לולאת משחק והתנגשויות" Route="GameFlyout"> <!-- [+] -->
        <ShellContent Title="תפוס את הכוכבים" <!-- [+] -->
                      ContentTemplate="{DataTemplate views:GamePage}" <!-- [+] -->
                      Route="GamePage" /> <!-- [+] -->
    </FlyoutItem> <!-- [+] -->
```

---

## 6. בדיקות יחידה שנוספו (`GameEngineTests.cs`)

- `MovePlayerToX_ClampsPlayerWithinFieldBounds`: מוודאת שהמחבט אינו יוצא מגבולות המסך.
- `StepFrame_WhenStarCollidesWithPlayer_IncreasesScoreAndRemovesItem` ו-`StepFrame_WhenThreeBombsHitPlayer_TriggersGameOver`: בודקות התנגשויות, ניקוד ו-`Game Over`.
- `GameViewModel_StartAndPauseCommands_ToggleCanExecuteCorrectly`: בודקת את פקודות השליטה.
