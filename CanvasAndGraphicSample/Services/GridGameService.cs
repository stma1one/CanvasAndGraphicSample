using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// מימוש משחק הלוח 3x3, מיפוי קואורדינטות מגע לתא (Row, Col) ובניית נתוני גרף עמודות.
/// </summary>
public class GridGameService : IGridGameService
{
    private const int GridSize = 3;
    private readonly char[,] _board = new char[GridSize, GridSize];

    private static readonly (int Row, int Col)[][] WinLines =
    [
        [(0, 0), (0, 1), (0, 2)],
        [(1, 0), (1, 1), (1, 2)],
        [(2, 0), (2, 1), (2, 2)],
        [(0, 0), (1, 0), (2, 0)],
        [(0, 1), (1, 1), (2, 1)],
        [(0, 2), (1, 2), (2, 2)],
        [(0, 0), (1, 1), (2, 2)],
        [(0, 2), (1, 1), (2, 0)]
    ];

    /// <inheritdoc />
    public char CurrentTurn { get; private set; } = 'X';

    /// <inheritdoc />
    public bool IsRoundOver { get; private set; }

    /// <inheritdoc />
    public int MoveCount { get; private set; }

    /// <inheritdoc />
    public int XWins { get; private set; }

    /// <inheritdoc />
    public int OWins { get; private set; }

    /// <inheritdoc />
    public int Draws { get; private set; }

    /// <inheritdoc />
    public (int Row, int Col)[]? WinningLine { get; private set; }

    /// <inheritdoc />
    public char GetCell(int row, int col) => _board[row, col];

    /// <inheritdoc />
    public (int Row, int Col)? MapPointToCell(PointF touchPoint, RectF boardBounds, int gridSize = 3)
    {
        if (boardBounds.Width <= 0 || boardBounds.Height <= 0 || gridSize <= 0)
            return null;

        if (!boardBounds.Contains(touchPoint))
            return null;

        float cellWidth = boardBounds.Width / gridSize;
        float cellHeight = boardBounds.Height / gridSize;

        int col = Math.Clamp((int)((touchPoint.X - boardBounds.X) / cellWidth), 0, gridSize - 1);
        int row = Math.Clamp((int)((touchPoint.Y - boardBounds.Y) / cellHeight), 0, gridSize - 1);

        return (row, col);
    }

    /// <inheritdoc />
    public GridMoveResult PlayMove(int row, int col)
    {
        if (IsRoundOver || row < 0 || row >= GridSize || col < 0 || col >= GridSize)
            return new GridMoveResult(false, null, false, WinningLine);

        if (_board[row, col] != '\0')
            return new GridMoveResult(false, null, false, WinningLine);

        char player = CurrentTurn;
        _board[row, col] = player;
        MoveCount++;

        foreach (var line in WinLines)
        {
            if (_board[line[0].Row, line[0].Col] == player &&
                _board[line[1].Row, line[1].Col] == player &&
                _board[line[2].Row, line[2].Col] == player)
            {
                IsRoundOver = true;
                WinningLine = line;
                if (player == 'X') XWins++; else OWins++;
                return new GridMoveResult(true, player, false, line);
            }
        }

        if (MoveCount == GridSize * GridSize)
        {
            IsRoundOver = true;
            Draws++;
            return new GridMoveResult(true, null, true, null);
        }

        CurrentTurn = player == 'X' ? 'O' : 'X';
        return new GridMoveResult(true, null, false, null);
    }

    /// <inheritdoc />
    public void ResetBoard()
    {
        Array.Clear(_board, 0, _board.Length);
        CurrentTurn = 'X';
        IsRoundOver = false;
        MoveCount = 0;
        WinningLine = null;
    }

    /// <inheritdoc />
    public void ResetAllStats()
    {
        ResetBoard();
        XWins = 0;
        OWins = 0;
        Draws = 0;
    }

    /// <inheritdoc />
    public IReadOnlyList<BarChartEntry> BuildChartEntries() =>
    [
        new BarChartEntry("X Wins", XWins, Color.FromArgb("#2563EB")),
        new BarChartEntry("O Wins", OWins, Color.FromArgb("#EA580C")),
        new BarChartEntry("Draws", Draws, Color.FromArgb("#64748B"))
    ];
}
