using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;
using Xunit;

namespace CanvasAndGraphicSample.Tests;

/// <summary>
/// בדיקות יחידה (xunit.v3) לשלב 4: מיפוי קואורדינטות ללוח משבצות, זיהוי ניצחון/תיקו וגרף עמודות.
/// </summary>
public class GridAndChartsTests
{
    [Theory]
    [InlineData(20f, 20f, 0, 0)]
    [InlineData(150f, 150f, 1, 1)]
    [InlineData(280f, 280f, 2, 2)]
    [InlineData(280f, 20f, 0, 2)]
    public void MapPointToCell_InsideBoard_ReturnsExpectedRowAndColumn(float x, float y, int expectedRow, int expectedCol)
    {
        var service = new GridGameService();
        var bounds = new RectF(0f, 0f, 300f, 300f);

        var cell = service.MapPointToCell(new PointF(x, y), bounds);

        Assert.NotNull(cell);
        Assert.Equal(expectedRow, cell.Value.Row);
        Assert.Equal(expectedCol, cell.Value.Col);
    }

    [Fact]
    public void MapPointToCell_OutsideBoard_ReturnsNull()
    {
        var service = new GridGameService();
        var bounds = new RectF(20f, 20f, 300f, 300f);

        var cell = service.MapPointToCell(new PointF(5f, 5f), bounds);

        Assert.Null(cell);
    }

    [Fact]
    public void PlayMove_WhenXCompletesTopRow_DetectsWinnerAndUpdatesChart()
    {
        var service = new GridGameService();

        service.PlayMove(0, 0); // X
        service.PlayMove(1, 0); // O
        service.PlayMove(0, 1); // X
        service.PlayMove(1, 1); // O
        var final = service.PlayMove(0, 2); // X wins!

        Assert.True(final.Accepted);
        Assert.Equal('X', final.Winner);
        Assert.NotNull(final.WinningLine);
        Assert.Equal(1, service.XWins);
        Assert.Equal(1, service.BuildChartEntries()[0].Value);
    }

    [Fact]
    public void PlayMove_OnOccupiedCell_IsRejected()
    {
        var service = new GridGameService();
        service.PlayMove(1, 1); // X

        var duplicate = service.PlayMove(1, 1);

        Assert.False(duplicate.Accepted);
        Assert.Equal('O', service.CurrentTurn);
    }

    [Fact]
    public void PlayMove_WhenBoardFullWithoutWinner_DetectsDraw()
    {
        var service = new GridGameService();
        // X O X / X O O / O X X -> Draw
        int[,] moves = { {0,0}, {0,1}, {0,2}, {1,1}, {1,0}, {1,2}, {2,1}, {2,0}, {2,2} };
        var lastResult = service.PlayMove(moves[0, 0], moves[0, 1]);
        for (int i = 1; i < moves.GetLength(0); i++)
        {
            lastResult = service.PlayMove(moves[i, 0], moves[i, 1]);
        }

        Assert.True(lastResult.IsDraw);
        Assert.Null(lastResult.Winner);
        Assert.Equal(1, service.Draws);
    }

    [Fact]
    public void GridAndChartsViewModel_CommandsUpdateCanExecuteAfterMoves()
    {
        var vm = new GridAndChartsViewModel(new GridGameService());
        Assert.False(vm.NewRoundCommand.CanExecute(null));
        Assert.False(vm.ResetStatsCommand.CanExecute(null));

        var bounds = new RectF(0, 0, 300, 300);
        vm.HandleBoardTap(new PointF(50, 50), bounds); // X (0,0)

        Assert.True(vm.NewRoundCommand.CanExecute(null));
        Assert.False(vm.ResetStatsCommand.CanExecute(null));
    }
}
