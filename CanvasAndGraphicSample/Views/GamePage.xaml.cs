using CanvasAndGraphicSample.Controls;
using CanvasAndGraphicSample.ViewModels;

namespace CanvasAndGraphicSample.Views;

/// <summary>
/// דף שלב 3: מנהל את טיימר ה-Game Loop (<see cref="IDispatcherTimer"/>) ומעביר מגע ל-GameViewModel.
/// </summary>
public partial class GamePage : ContentPage
{
    private readonly GameViewModel _viewModel;
    private IDispatcherTimer? _gameTimer;

    public GamePage(GameViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        GameCanvas.Drawable = new GameCanvasDrawable(_viewModel);
    }

    /// <inheritdoc />
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _gameTimer = Dispatcher.CreateTimer();
        _gameTimer.Interval = TimeSpan.FromMilliseconds(20);
        _gameTimer.Tick += OnGameTimerTick;

        _viewModel.RedrawRequested += OnRedrawRequested;
        _viewModel.RunningStateChanged += OnRunningStateChanged;

        if (_viewModel.IsRunning)
        {
            _gameTimer.Start();
        }
        GameCanvas.Invalidate();
    }

    /// <inheritdoc />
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

    private void OnGameTimerTick(object? sender, EventArgs e)
    {
        _viewModel.Tick();
    }

    private void OnRunningStateChanged(object? sender, bool isRunning)
    {
        if (_gameTimer is null)
            return;

        if (isRunning)
            _gameTimer.Start();
        else
            _gameTimer.Stop();
    }

    private void OnRedrawRequested(object? sender, EventArgs e)
    {
        GameCanvas.Invalidate();
    }

    private void OnCanvasSizeChanged(object? sender, EventArgs e)
    {
        if (GameCanvas.Width > 0 && GameCanvas.Height > 0)
        {
            _viewModel.UpdateFieldSize((float)GameCanvas.Width, (float)GameCanvas.Height);
        }
    }

    private void OnCanvasTouch(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length > 0)
        {
            _viewModel.MovePlayer(e.Touches[0].X);
        }
    }
}
