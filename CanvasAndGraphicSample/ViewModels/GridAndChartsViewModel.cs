using System.Windows.Input;
using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// ViewModel עבור שלב 4: לוח משבצות אינטראקטיבי (3x3) וגרף עמודות חי על גבי שני פקדי GraphicsView.
/// </summary>
public class GridAndChartsViewModel : BaseViewModel
{
    private readonly IGridGameService _gridService;
    private string _statusMessage = "תור שחקן X — הקישו על משבצת בלוח.";

    private readonly Command _newRoundCommand;
    private readonly Command _resetStatsCommand;

    /// <summary>מודיע ל-View שיש לרענן את שני משטחי ה-Canvas (הלוח והגרף).</summary>
    public event EventHandler? RedrawRequested;

    public GridAndChartsViewModel(IGridGameService gridService)
    {
        _gridService = gridService ?? throw new ArgumentNullException(nameof(gridService));
        Title = "שלב 4: לוח משבצות וגרפים";

        _newRoundCommand = new Command(StartNewRound, () => _gridService.MoveCount > 0);
        _resetStatsCommand = new Command(ResetAll, () => (_gridService.XWins + _gridService.OWins + _gridService.Draws) > 0);
    }

    /// <summary>הודעת מצב המשחק הנוכחית.</summary>
    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
                return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    /// <summary>סיכום מספרי של הניצחונות והתיקו.</summary>
    public string ScoreSummary =>
        $"X: {_gridService.XWins}  |  O: {_gridService.OWins}  |  תיקו: {_gridService.Draws}";

    /// <summary>גישה לקריאת תא בלוח עבור ה-Drawable.</summary>
    public char GetCell(int row, int col) => _gridService.GetCell(row, col);

    /// <summary>שלושת התאים המנצחים (אם יש מנצח).</summary>
    public (int Row, int Col)[]? WinningLine => _gridService.WinningLine;

    /// <summary>רשימת עמודות הגרף העדכנית.</summary>
    public IReadOnlyList<BarChartEntry> ChartEntries => _gridService.BuildChartEntries();

    /// <summary>פקודה להתחלת סיבוב חדש (פעילה רק לאחר שבוצע מהלך).</summary>
    public ICommand NewRoundCommand => _newRoundCommand;

    /// <summary>פקודה לאיפוס מלא של סטטיסטיקת הגרף.</summary>
    public ICommand ResetStatsCommand => _resetStatsCommand;

    /// <summary>
    /// מקבלת את נקודת המגע וגבולות הלוח, ממירה לתא (Row, Col) ומבצעת מהלך.
    /// </summary>
    public void HandleBoardTap(PointF touchPoint, RectF boardBounds)
    {
        var cell = _gridService.MapPointToCell(touchPoint, boardBounds);
        if (cell is null)
            return;

        var result = _gridService.PlayMove(cell.Value.Row, cell.Value.Col);
        if (!result.Accepted)
            return;

        if (result.Winner is not null)
        {
            StatusMessage = $"🎉 שחקן {result.Winner} ניצח בסיבוב! לחצו 'סיבוב חדש'.";
        }
        else if (result.IsDraw)
        {
            StatusMessage = "תיקו! לחצו 'סיבוב חדש' להמשך.";
        }
        else
        {
            StatusMessage = $"תור שחקן {_gridService.CurrentTurn} — הקישו על משבצת פנויה.";
        }

        RefreshState();
    }

    private void StartNewRound()
    {
        _gridService.ResetBoard();
        StatusMessage = "סיבוב חדש! תור שחקן X.";
        RefreshState();
    }

    private void ResetAll()
    {
        _gridService.ResetAllStats();
        StatusMessage = "הסטטיסטיקה והלוח אופסו. תור שחקן X.";
        RefreshState();
    }

    private void RefreshState()
    {
        OnPropertyChanged(nameof(ScoreSummary));
        _newRoundCommand.ChangeCanExecute();
        _resetStatsCommand.ChangeCanExecute();
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
}
