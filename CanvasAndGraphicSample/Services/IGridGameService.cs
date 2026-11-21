using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// חוזה לשירות משחק לוח משבצות (3x3) וחישוב נתוני גרף סטטיסטיקה.
/// </summary>
public interface IGridGameService
{
    /// <summary>התור הנוכחי ('X' או 'O').</summary>
    char CurrentTurn { get; }

    /// <summary>האם הסיבוב הנוכחי הסתיים (ניצחון או תיקו).</summary>
    bool IsRoundOver { get; }

    /// <summary>מספר המהלכים שבוצעו בסיבוב הנוכחי.</summary>
    int MoveCount { get; }

    /// <summary>ניצחונות X, ניצחונות O ותוצאות תיקו.</summary>
    int XWins { get; }
    int OWins { get; }
    int Draws { get; }

    /// <summary>שלושת התאים המנצחים (אם יש מנצח בסיבוב הנוכחי).</summary>
    (int Row, int Col)[]? WinningLine { get; }

    /// <summary>קוראת את הערך בתא נתון ('X', 'O' או '\0' לתא ריק).</summary>
    char GetCell(int row, int col);

    /// <summary>ממירה נקודת מגע (PointF) על ה-Canvas לאינדקס תא (Row, Col) בלוח משבצות.</summary>
    (int Row, int Col)? MapPointToCell(PointF touchPoint, RectF boardBounds, int gridSize = 3);

    /// <summary>מבצעת מהלך בתא שנבחר ומחזירה את תוצאת המהלך.</summary>
    GridMoveResult PlayMove(int row, int col);

    /// <summary>מאפסת את הלוח לסיבוב חדש (ושומרת על טבלת הניקוד).</summary>
    void ResetBoard();

    /// <summary>מאפסת גם את הלוח וגם את כל נתוני הגרף.</summary>
    void ResetAllStats();

    /// <summary>בונה את רשימת העמודות עבור גרף הסטטיסטיקה.</summary>
    IReadOnlyList<BarChartEntry> BuildChartEntries();
}
