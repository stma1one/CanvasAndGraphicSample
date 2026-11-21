using CanvasAndGraphicSample.Controls;
using CanvasAndGraphicSample.ViewModels;

namespace CanvasAndGraphicSample.Views;

/// <summary>
/// דף שלב 2: מאזין לאירועי מגע של GraphicsView ומעביר נקודות PointF טהורות ל-SignatureViewModel.
/// </summary>
public partial class SignaturePage : ContentPage
{
    private readonly SignatureViewModel _viewModel;

    /// <summary>
    /// מקבל את ה-ViewModel מה-DI ומחבר את <see cref="SignatureDrawable"/> למשטח הציור.
    /// </summary>
    public SignaturePage(SignatureViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        SignatureCanvas.Drawable = new SignatureDrawable(_viewModel);
    }

    /// <inheritdoc />
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RedrawRequested += OnRedrawRequested;
        SignatureCanvas.Invalidate();
    }

    /// <inheritdoc />
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.RedrawRequested -= OnRedrawRequested;
    }

    private void OnRedrawRequested(object? sender, EventArgs e)
    {
        SignatureCanvas.Invalidate();
    }

    private void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length > 0)
        {
            _viewModel.BeginStroke(e.Touches[0]);
        }
    }

    private void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length > 0)
        {
            _viewModel.ExtendStroke(e.Touches[0]);
        }
    }

    private void OnEndInteraction(object? sender, TouchEventArgs e)
    {
        _viewModel.EndStroke();
    }
}
