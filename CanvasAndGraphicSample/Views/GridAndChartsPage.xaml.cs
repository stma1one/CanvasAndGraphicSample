using CanvasAndGraphicSample.Controls;
using CanvasAndGraphicSample.ViewModels;

namespace CanvasAndGraphicSample.Views;

/// <summary>
/// דף שלב 4: מחבר בין שני פקדי GraphicsView (לוח משבצות וגרף עמודות) ל-GridAndChartsViewModel.
/// </summary>
public partial class GridAndChartsPage : ContentPage
{
    private readonly GridAndChartsViewModel _viewModel;
    private readonly GridBoardDrawable _boardDrawable;

    public GridAndChartsPage(GridAndChartsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        _boardDrawable = new GridBoardDrawable(_viewModel);
        GridBoardCanvas.Drawable = _boardDrawable;
        StatsChartCanvas.Drawable = new StatsBarChartDrawable(_viewModel);
    }

    /// <inheritdoc />
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RedrawRequested += OnRedrawRequested;
        InvalidateBoth();
    }

    /// <inheritdoc />
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.RedrawRequested -= OnRedrawRequested;
    }

    private void OnRedrawRequested(object? sender, EventArgs e)
    {
        InvalidateBoth();
    }

    private void InvalidateBoth()
    {
        GridBoardCanvas.Invalidate();
        StatsChartCanvas.Invalidate();
    }

    private void OnBoardTouch(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length > 0)
        {
            _viewModel.HandleBoardTap(e.Touches[0], _boardDrawable.LastBoardBounds);
        }
    }
}
