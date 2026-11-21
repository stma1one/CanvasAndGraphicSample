using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;
using Xunit;

namespace CanvasAndGraphicSample.Tests;

/// <summary>
/// בדיקות יחידה (xunit.v3) לשלב 2: שירות החתימה הדיגיטלית וה-SignatureViewModel.
/// </summary>
public class SignatureTests
{
    private sealed class FakeSignatureService : ISignatureService
    {
        private readonly SignatureService _inner = new();
        public int SaveCallCount { get; private set; }

        public SignatureValidationResult ValidateSignature(IReadOnlyList<DrawingStroke> strokes)
            => _inner.ValidateSignature(strokes);

        public RectF CalculateBoundingBox(IReadOnlyList<DrawingStroke> strokes)
            => _inner.CalculateBoundingBox(strokes);

        public string ExportSignatureSvg(IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight)
            => _inner.ExportSignatureSvg(strokes, canvasWidth, canvasHeight);

        public Task<string> SaveSignatureSvgAsync(string signerName, IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight)
        {
            SaveCallCount++;
            return Task.FromResult($"/fake/sig_{signerName}.svg");
        }
    }

    [Fact]
    public void ValidateSignature_WhenEmpty_ReturnsInvalid()
    {
        var service = new SignatureService();
        var result = service.ValidateSignature([]);

        Assert.False(result.IsValid);
        Assert.Equal(0, result.TotalPoints);
    }

    [Fact]
    public void ValidateSignature_WhenTooShortTap_ReturnsInvalid()
    {
        var service = new SignatureService();
        var stroke = new DrawingStroke(Colors.Black, 4f, new PointF(10, 10));
        stroke.TryAddPoint(new PointF(15, 12));

        var result = service.ValidateSignature([stroke]);

        Assert.False(result.IsValid);
        Assert.Equal(2, result.TotalPoints);
    }

    [Fact]
    public void ValidateSignature_WhenWideAndDetailed_ReturnsValidAndBoundingBox()
    {
        var service = new SignatureService();
        var stroke = new DrawingStroke(Colors.Blue, 4f, new PointF(20, 50));
        for (int i = 1; i <= 15; i++)
        {
            stroke.TryAddPoint(new PointF(20 + i * 6f, 50 + (i % 2 == 0 ? 10f : -10f)));
        }

        var result = service.ValidateSignature([stroke]);

        Assert.True(result.IsValid);
        Assert.Equal(16, result.TotalPoints);
        Assert.Equal(90f, result.BoundingBox.Width, 1);
    }

    [Fact]
    public void ExportSignatureSvg_GeneratesValidSvgPathMarkup()
    {
        var service = new SignatureService();
        var stroke = new DrawingStroke(Color.FromArgb("#1E3A8A"), 4f, new PointF(10, 20));
        stroke.TryAddPoint(new PointF(30, 40));

        string svg = service.ExportSignatureSvg([stroke], 300f, 200f);

        Assert.Contains("<svg", svg);
        Assert.Contains("M 10 20 L 30 40", svg);
        Assert.Contains("stroke-width=\"4\"", svg);
    }

    [Fact]
    public void SignatureViewModel_UndoAndClear_ToggleCanExecuteProperly()
    {
        var vm = new SignatureViewModel(new FakeSignatureService());
        Assert.False(vm.UndoCommand.CanExecute(null));
        Assert.False(vm.ClearCommand.CanExecute(null));

        vm.BeginStroke(new PointF(10, 10));
        vm.ExtendStroke(new PointF(30, 30));
        vm.EndStroke();

        Assert.True(vm.UndoCommand.CanExecute(null));
        Assert.True(vm.ClearCommand.CanExecute(null));

        vm.UndoCommand.Execute(null);
        Assert.Empty(vm.Strokes);
        Assert.False(vm.UndoCommand.CanExecute(null));
    }

    [Fact]
    public async Task SignatureViewModel_SaveSignatureAsync_CallsServiceWhenValid()
    {
        var fake = new FakeSignatureService();
        var vm = new SignatureViewModel(fake);
        vm.AddDemoSignatureCommand.Execute(null);

        await vm.SaveSignatureAsync();

        Assert.Equal(1, fake.SaveCallCount);
        Assert.Contains("נשמר בהצלחה", vm.StatusMessage);
        Assert.False(vm.IsLoading);
    }
}
