using CanvasAndGraphicSample.Controls;
using CanvasAndGraphicSample.ViewModels;

namespace CanvasAndGraphicSample.Views;

/// <summary>
/// דף התצוגה של שלב 1: חיבור בין <see cref="BasicShapesViewModel"/> לבין <see cref="BasicShapesDrawable"/>.
/// הקוד-מאחורי (Code-Behind) מטפל אך ורק בחיבור ה-BindingContext ובהפעלת Invalidate() על ה-GraphicsView.
/// </summary>
public partial class BasicShapesPage : ContentPage
{
    private readonly BasicShapesViewModel _viewModel;

    /// <summary>
    /// מקבלת את ה-ViewModel ממיכל הזרקת התלויות (DI) ומחברת את ה-Drawable למשטח הציור.
    /// </summary>
    /// <param name="viewModel">ה-ViewModel המוזרק של המסך.</param>
    public BasicShapesPage(BasicShapesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        ShapesCanvas.Drawable = new BasicShapesDrawable(_viewModel);
    }

    /// <inheritdoc />
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RedrawRequested += OnRedrawRequested;
        ShapesCanvas.Invalidate();
    }

    /// <inheritdoc />
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.RedrawRequested -= OnRedrawRequested;
    }

    private void OnRedrawRequested(object? sender, EventArgs e)
    {
        ShapesCanvas.Invalidate();
    }
}
