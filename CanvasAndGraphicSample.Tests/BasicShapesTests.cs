using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using Xunit;

namespace CanvasAndGraphicSample.Tests;

/// <summary>
/// בדיקות יחידה (xunit.v3) עבור שירות הפלטות וה-ViewModel של שלב 1 (צורות בסיסיות).
/// הבדיקות מוודאות לוגיקה טהורה ללא תלות במסך או באמולטור.
/// </summary>
public class BasicShapesTests
{
    [Fact]
    public void ShapePaletteService_GetPalettes_ReturnsAtLeastThreeDistinctPalettes()
    {
        // Arrange
        var service = new ShapePaletteService();

        // Act
        var palettes = service.GetPalettes();

        // Assert
        Assert.True(palettes.Count >= 3);
        Assert.All(palettes, p => Assert.False(string.IsNullOrWhiteSpace(p.Name)));
    }

    [Theory]
    [InlineData(-5f, 1f)]
    [InlineData(0f, 1f)]
    [InlineData(4f, 4f)]
    [InlineData(10f, 10f)]
    [InlineData(25f, 10f)]
    public void ShapePaletteService_ClampStrokeSize_ClampsToAllowedBounds(float input, float expected)
    {
        // Arrange
        var service = new ShapePaletteService();

        // Act
        float result = service.ClampStrokeSize(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void BasicShapesViewModel_InitialState_HasDefaultValuesAndResetDisabled()
    {
        // Arrange
        var vm = new BasicShapesViewModel(new ShapePaletteService());

        // Assert
        Assert.True(vm.ShowGrid);
        Assert.True(vm.ShowFill);
        Assert.Equal(3f, vm.StrokeSize);
        Assert.Equal("ים ותכלת", vm.SelectedPaletteName);
        Assert.False(vm.ResetCommand.CanExecute(null));
        Assert.True(vm.IncreaseStrokeCommand.CanExecute(null));
        Assert.True(vm.DecreaseStrokeCommand.CanExecute(null));
    }

    [Fact]
    public void IncreaseStrokeCommand_AtMaxStrokeSize_CannotExecute()
    {
        // Arrange
        var service = new ShapePaletteService();
        var vm = new BasicShapesViewModel(service);

        // Act
        vm.StrokeSize = service.MaxStrokeSize;

        // Assert
        Assert.False(vm.IncreaseStrokeCommand.CanExecute(null));
        Assert.True(vm.DecreaseStrokeCommand.CanExecute(null));
    }

    [Fact]
    public void DecreaseStrokeCommand_AtMinStrokeSize_CannotExecute()
    {
        // Arrange
        var service = new ShapePaletteService();
        var vm = new BasicShapesViewModel(service);

        // Act
        vm.StrokeSize = service.MinStrokeSize;

        // Assert
        Assert.False(vm.DecreaseStrokeCommand.CanExecute(null));
        Assert.True(vm.IncreaseStrokeCommand.CanExecute(null));
    }

    [Fact]
    public void NextPaletteCommand_CyclesThroughPalettesAndRequestsRedraw()
    {
        // Arrange
        var vm = new BasicShapesViewModel(new ShapePaletteService());
        int redrawCount = 0;
        vm.RedrawRequested += (_, _) => redrawCount++;

        // Act
        vm.NextPaletteCommand.Execute(null);

        // Assert
        Assert.Equal("שקיעה חמה", vm.SelectedPaletteName);
        Assert.True(vm.ResetCommand.CanExecute(null));
        Assert.Equal(1, redrawCount);
    }

    [Fact]
    public void ResetCommand_RestoresDefaultsAndDisablesItself()
    {
        // Arrange
        var vm = new BasicShapesViewModel(new ShapePaletteService());
        vm.NextPaletteCommand.Execute(null);
        vm.ShowGrid = false;
        vm.ShowFill = false;
        vm.StrokeSize = 8f;

        // Act
        vm.ResetCommand.Execute(null);

        // Assert
        Assert.Equal("ים ותכלת", vm.SelectedPaletteName);
        Assert.True(vm.ShowGrid);
        Assert.True(vm.ShowFill);
        Assert.Equal(3f, vm.StrokeSize);
        Assert.False(vm.ResetCommand.CanExecute(null));
    }
}
