using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using Xunit;

namespace CanvasAndGraphicSample.Tests;

/// <summary>
/// בדיקות יחידה (xunit.v3) לשלב 3: מנוע המשחק הדו-ממדי וה-GameViewModel.
/// </summary>
public class GameEngineTests
{
    [Fact]
    public void MovePlayerToX_ClampsPlayerWithinFieldBounds()
    {
        var engine = new GameEngineService();
        engine.Reset(300f, 400f);

        engine.MovePlayerToX(-50f);
        Assert.Equal(0f, engine.PlayerRect.X);

        engine.MovePlayerToX(500f);
        Assert.Equal(300f - engine.PlayerRect.Width, engine.PlayerRect.X);
    }

    [Fact]
    public void StepFrame_WhenStarCollidesWithPlayer_IncreasesScoreAndRemovesItem()
    {
        var engine = new GameEngineService();
        engine.Reset(300f, 400f);
        float playerCenterX = engine.PlayerRect.Center.X;
        float justAbovePlayerY = engine.PlayerRect.Y - 5f;

        engine.SpawnItem(new FallingItem(1, playerCenterX, justAbovePlayerY, 16f, 10f, FallingItemKind.Star));
        engine.StepFrame();

        Assert.Equal(10, engine.Score);
        Assert.Equal(3, engine.Lives);
        Assert.Empty(engine.Items);
    }

    [Fact]
    public void StepFrame_WhenThreeBombsHitPlayer_TriggersGameOver()
    {
        var engine = new GameEngineService();
        engine.Reset(300f, 400f);
        float cx = engine.PlayerRect.Center.X;
        float y = engine.PlayerRect.Y - 4f;

        for (int i = 1; i <= 3; i++)
        {
            engine.SpawnItem(new FallingItem(i, cx, y, 16f, 10f, FallingItemKind.Bomb));
            engine.StepFrame();
        }

        Assert.Equal(0, engine.Lives);
        Assert.True(engine.IsGameOver);
    }

    [Fact]
    public void StepFrame_RemovesItemsFallingPastBottom()
    {
        var engine = new GameEngineService();
        engine.Reset(300f, 400f);
        engine.SpawnItem(new FallingItem(1, 20f, 415f, 10f, 5f, FallingItemKind.Star));

        engine.StepFrame();

        Assert.Empty(engine.Items);
        Assert.Equal(0, engine.Score);
    }

    [Fact]
    public void GameViewModel_StartAndPauseCommands_ToggleCanExecuteCorrectly()
    {
        var vm = new GameViewModel(new GameEngineService());

        Assert.True(vm.StartCommand.CanExecute(null));
        Assert.False(vm.PauseCommand.CanExecute(null));

        vm.StartCommand.Execute(null);
        Assert.True(vm.IsRunning);
        Assert.False(vm.StartCommand.CanExecute(null));
        Assert.True(vm.PauseCommand.CanExecute(null));

        vm.PauseCommand.Execute(null);
        Assert.False(vm.IsRunning);
        Assert.True(vm.StartCommand.CanExecute(null));
    }
}
