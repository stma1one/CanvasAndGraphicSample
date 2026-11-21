using System.Windows.Input;
using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// ViewModel עבור שלב 3: מיני-משחק 2D ("תפוס את הכוכבים") על GraphicsView.
/// מתאם בין לולאת המשחק (Game Loop), פקודות השליטה ומנוע הפיזיקה (<see cref="IGameEngineService"/>).
/// </summary>
public class GameViewModel : BaseViewModel
{
    private const int SpawnIntervalTicks = 28;

    private readonly IGameEngineService _engine;
    private int _tickCounter;
    private bool _isRunning;
    private int _highScore;

    private readonly Command _startCommand;
    private readonly Command _pauseCommand;
    private readonly Command _resetCommand;

    /// <summary>מודיע ל-View שיש לצייר מחדש את פריים המשחק הנוכחי.</summary>
    public event EventHandler? RedrawRequested;

    /// <summary>מודיע ל-View מתי להפעיל או לעצור את הטיימר (IDispatcherTimer).</summary>
    public event EventHandler<bool>? RunningStateChanged;

    /// <summary>יוצר ViewModel למשחק ומקבל את מנוע הפיזיקה באמצעות DI.</summary>
    public GameViewModel(IGameEngineService engine)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        Title = "שלב 3: לולאת משחק והתנגשויות";

        // זימון 3 אובייקטים התחלתיים להמחשה מיידית על המגרש
        SeedPreviewItems();

        _startCommand = new Command(StartGame, () => !IsRunning && !IsGameOver);
        _pauseCommand = new Command(PauseGame, () => IsRunning);
        _resetCommand = new Command(ResetGame);
    }

    /// <summary>מלבן השחקן לציור על ה-Canvas.</summary>
    public RectF PlayerRect => _engine.PlayerRect;

    /// <summary>רשימת האובייקטים הנופלים לציור על ה-Canvas.</summary>
    public IReadOnlyList<FallingItem> Items => _engine.Items;

    /// <summary>הניקוד הנוכחי.</summary>
    public int Score => _engine.Score;

    /// <summary>מספר החיים הנותרים.</summary>
    public int Lives => _engine.Lives;

    /// <summary>השיא הגבוה ביותר שהושג בהפעלה הנוכחית.</summary>
    public int HighScore
    {
        get => _highScore;
        private set
        {
            if (_highScore == value)
                return;
            _highScore = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HudSummary));
        }
    }

    /// <summary>האם המשחק רץ כרגע.</summary>
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning == value)
                return;
            _isRunning = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusBanner));
            _startCommand.ChangeCanExecute();
            _pauseCommand.ChangeCanExecute();
            RunningStateChanged?.Invoke(this, _isRunning);
        }
    }

    /// <summary>האם המשחק הסתיים.</summary>
    public bool IsGameOver => _engine.IsGameOver;

    /// <summary>שורת HUD המציגה ניקוד, שיא וחיים.</summary>
    public string HudSummary => $"ניקוד: {Score}  |  שיא: {HighScore}  |  חיים: {new string('❤', Math.Max(0, Lives))}";

    /// <summary>הודעת מצב המשחק.</summary>
    public string StatusBanner => IsGameOver
        ? "המשחק הסתיים! לחצו על 'משחק חדש' כדי לנסות שוב."
        : IsRunning
            ? "גררו את האצבע ימינה ושמאלה — תפסו כוכבים והימנעו מפצצות!"
            : "לחצו על 'התחל משחק' להפעלת לולאת ה-Game Loop.";

    /// <summary>פקודת התחלת/המשך משחק.</summary>
    public ICommand StartCommand => _startCommand;

    /// <summary>פקודת השהיית משחק.</summary>
    public ICommand PauseCommand => _pauseCommand;

    /// <summary>פקודת איפוס והתחלה מחדש.</summary>
    public ICommand ResetCommand => _resetCommand;

    /// <summary>מעדכנת את ממדי המגרש כאשר גודל ה-GraphicsView משתנה.</summary>
    public void UpdateFieldSize(float width, float height)
    {
        _engine.ResizeField(width, height);
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>מזיזה את השחקן לפי קואורדינטת ה-X של האצבע.</summary>
    public void MovePlayer(float touchX)
    {
        _engine.MovePlayerToX(touchX);
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>מופעלת בכל פעימה של הטיימר (Game Loop Tick) ומקדמת פריים אחד.</summary>
    public void Tick()
    {
        if (!IsRunning)
            return;

        _tickCounter++;
        if (_tickCounter % SpawnIntervalTicks == 0)
        {
            _engine.SpawnItem();
        }

        _engine.StepFrame();

        if (_engine.Score > HighScore)
        {
            HighScore = _engine.Score;
        }

        if (_engine.IsGameOver)
        {
            IsRunning = false;
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(StatusBanner));
            _startCommand.ChangeCanExecute();
        }

        NotifyHudAndRedraw();
    }

    private void StartGame()
    {
        if (IsGameOver)
            return;
        IsRunning = true;
    }

    private void PauseGame()
    {
        IsRunning = false;
    }

    private void ResetGame()
    {
        IsRunning = false;
        _tickCounter = 0;
        _engine.Reset(_engine.FieldWidth, _engine.FieldHeight);
        SeedPreviewItems();
        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(StatusBanner));
        _startCommand.ChangeCanExecute();
        NotifyHudAndRedraw();
    }

    private void SeedPreviewItems()
    {
        _engine.SpawnItem(new FallingItem(1001, 90f, 80f, 16f, 3.6f, FallingItemKind.Star));
        _engine.SpawnItem(new FallingItem(1002, 230f, 150f, 16f, 4.0f, FallingItemKind.Star));
        _engine.SpawnItem(new FallingItem(1003, 165f, 220f, 16f, 4.2f, FallingItemKind.Bomb));
    }

    private void NotifyHudAndRedraw()
    {
        OnPropertyChanged(nameof(Score));
        OnPropertyChanged(nameof(Lives));
        OnPropertyChanged(nameof(HudSummary));
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
}
