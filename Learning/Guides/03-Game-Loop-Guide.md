# שלב 3: לולאת משחק (Game Loop), אנימציה וזיהוי התנגשויות על Canvas

> [!NOTE]
> **Branch תואם בפרויקט:** `03-game-loop-and-collisions` (מצטבר על גבי שלבים 1 ו-2)
>
> **מטרת השלב:** לבנות מיני-משחק דו-ממדי מלא (**"תפוס את הכוכבים"**) על גבי `GraphicsView`, תוך הפרדה נקייה בין **מנוע פיזיקה טהור** (`IGameEngineService`), **ניהול מצב ופקודות** (`GameViewModel`), **לולאת משחק** (`IDispatcherTimer`) ו**ציור גרפי** (`GameCanvasDrawable`).

![מסך המשחק "תפוס את הכוכבים" בזמן ריצה על אמולטור Android — כוכבים, פצצה, מחבט שחקן ופס HUD](../Images/Game-live.png)

---

## 1. איך זה יעזור לתלמיד שרוצה לבנות משחק בפרויקט האישי?

כמעט כל משחק 2D (שובר לבנים, חללית שיורה במטאורים, Flappy Bird, התחמקות ממכשולים) עובד באותו מחזור של **3 שלבים קבועים** כ-50 פעמים בשנייה:
1. **קלט (Input):** האצבע זזה על ה-`GraphicsView` ומעדכנת את מיקום השחקן (`MovePlayerToX`).
2. **עדכון פיזיקה (Update / `StepFrame`):** כל האובייקטים זזים, נבדקות התנגשויות (`IntersectsWith`), ומתעדכנים הניקוד והחיים.
3. **ציור מחדש (Render / `Invalidate()`):** ה-`IDrawable` מצייר את כל האובייקטים במיקומם החדש.

---

## 2. צעד 1 — מודל אובייקט נופל (`FallingItem`) ו-`FallingItemKind`

**מיקום הקבצים:** `Models/FallingItemKind.cs` ו-`Models/FallingItem.cs`

```csharp
namespace CanvasAndGraphicSample.Models;

public enum FallingItemKind
{
    Star, // כוכב זהב (+10 נקודות)
    Bomb  // פצצה (-1 חיים)
}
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
    /// <summary>מחזירה את מלבן ההתנגשות (Hitbox) של האובייקט.</summary>
    public RectF GetBounds() => new(X - Radius, Y - Radius, Radius * 2f, Radius * 2f);
}
```

> [!IMPORTANT]
> **שיקול עיצובי — למה `record` עם ביטוי `with` במשחק?**
> בכל פריים, במקום לשנות את השדה `item.Y += item.SpeedY` ישירות, אנו כותבים:
> `FallingItem moved = _items[i] with { Y = _items[i].Y + _items[i].SpeedY };`
> ביטוי `with` יוצר עותק חדש עם `Y` מעודכן ושומר את שאר התכונות זהות. כך כל פריים מבוסס על נתונים בלתי-משתנים (Immutable), מה שמונע באגים של שינוי אקראי בזמן שה-`Canvas` מצייר את הפריים!

---

## 3. צעד 2 — מנוע המשחק הטהור (`IGameEngineService` ו-`GameEngineService`)

**מיקום הקבצים:** `Services/IGameEngineService.cs` ו-`Services/GameEngineService.cs`

הפרדת מנוע המשחק ל-`Service` נפרד (שאינו מכיר את `GraphicsView` או את הטיימר) מאפשרת לנו לבדוק התנגשויות, גבולות מסך ו-`Game Over` ב-`xunit.v3` תוך מילישניות!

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
    if (explicitItem is not null)
    {
        _items.Add(explicitItem);
        return;
    }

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
    if (IsGameOver)
        return;

    for (int i = _items.Count - 1; i >= 0; i--)
    {
        FallingItem moved = _items[i] with { Y = _items[i].Y + _items[i].SpeedY };

        if (PlayerRect.IntersectsWith(moved.GetBounds()))
        {
            if (moved.Kind == FallingItemKind.Star)
                Score += 10;
            else
                Lives = Math.Max(0, Lives - 1);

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
> **למה הלולאה רצה מהסוף להתחלה (`for (int i = _items.Count - 1; i >= 0; i--)`)?**
> כאשר מוחקים איבר מרשימה (`RemoveAt(i)`) בזמן מעבר עליה **מהתחלה לסוף**, כל האיברים שאחריו זזים אינדקס אחד אחורה — ואז מדלגים בטעות על איבר או מקבלים שגיאת ריצה (`InvalidOperationException` ב-`foreach`)! מעבר מהסוף להתחלה פותר את הבעיה בצורה בטוחה ונקייה.

> [!NOTE]
> **איך עובד `RectF.IntersectsWith` (AABB Collision)?**
> **AABB** (Axis-Aligned Bounding Box) בודק האם שני מלבנים (מלבן השחקן `PlayerRect` ומלבן הגבולות של האובייקט `moved.GetBounds()`) חופפים זה לזה. `.NET MAUI` מספקת את הבדיקה הזו מוכנה בתוך `RectF.IntersectsWith(...)`!

### טבלת תכונות ופעולות — `GameEngineService`

| שם | סוג | תפקיד והסבר |
| :--- | :--- | :--- |
| `PlayerRect` | `RectF` | מיקום וגודל המחבט בתחתית המגרש. |
| `Items` | `IReadOnlyList<FallingItem>` | רשימת הכוכבים והפצצות הנופלים כרגע. |
| `Score` / `Lives` / `IsGameOver` | `int` / `int` / `bool` | מצב הניקוד, החיים והאם המשחק הסתיים. |
| `MovePlayerToX(float)` | `void` | מזיזה את המחבט למרכז האצבע ושומרת שלא יברח מחוץ למסך (`Math.Clamp`). |
| `SpawnItem(FallingItem?)` | `void` | מזמנת כוכב/פצצה אקראיים (או פריט קבוע מראש עבור בדיקות יחידה). |
| `StepFrame()` | `void` | מקדמת פריים אחד, בודקת התנגשויות ומנקה פריטים שיצאו מתחתית המסך. |

---

## 4. צעד 3 — ה-ViewModel (`GameViewModel`), הטיימר ב-`GamePage` והציור ב-`GameCanvasDrawable`

### א. לולאת ה-Tick ב-`ViewModels/GameViewModel.cs`

```csharp
public void Tick()
{
    if (!IsRunning) return;

    _tickCounter++;
    if (_tickCounter % SpawnIntervalTicks == 0)
        _engine.SpawnItem();

    _engine.StepFrame();

    if (_engine.Score > HighScore)
        HighScore = _engine.Score;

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
> **למה משתמשים ב-`Dispatcher.CreateTimer()` ולא ב-`System.Timers.Timer`?**
> `IDispatcherTimer` מריץ את הפעימות ישירות על ה-**UI Thread**, כך שקריאה ל-`GameCanvas.Invalidate()` ועדכון `Binding` בטוחים לחלוטין ללא צורך ב-`MainThread.BeginInvokeOnMainThread`! ועצירתו ב-`OnDisappearing` מבטיחה שהמשחק לא ממשיך לרוץ ברקע כשעוברים למסך אחר ב-Flyout.

### ג. ציור כוכב בעל 5 קודקודים בעזרת טריגונומטריה ב-`GameCanvasDrawable.cs`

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

        if (i == 0) path.MoveTo(px, py);
        else path.LineTo(px, py);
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

- `MovePlayerToX_ClampsPlayerWithinFieldBounds`: מוודאת שהשחקן אינו יוצא מגבול שמאל (`0`) או גבול ימין (`FieldWidth - Width`).
- `StepFrame_WhenStarCollidesWithPlayer_IncreasesScoreAndRemovesItem`: מוודאת תפיסת כוכב (`+10` נקודות והסרת הכוכב).
- `StepFrame_WhenThreeBombsHitPlayer_TriggersGameOver`: מוודאת ש-3 פגיעות פצצה מורידות את החיים ל-0 ומפעילות `IsGameOver`.
- `StepFrame_RemovesItemsFallingPastBottom`: מוודאת ניקוי זיכרון של פריטים שיצאו מתחתית המסך.
- `GameViewModel_StartAndPauseCommands_ToggleCanExecuteCorrectly`: מוודאת נעילה ופתיחה הדדית של כפתורי התחלה והשהיה.
