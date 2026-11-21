namespace CanvasAndGraphicSample.Models;

/// <summary>
/// תוצאת מהלך בלוח המשבצות (איקס-עיגול).
/// עושה שימוש ב-Named Tuple <c>(int Row, int Col)</c> לייצוג קואורדינטות תאים בשורת ניצחון.
/// </summary>
/// <param name="Accepted">האם המהלך התקבל (התא היה פנוי והמשחק פעיל).</param>
/// <param name="Winner">המנצח ('X' או 'O') אם יש כזה; אחרת <c>null</c>.</param>
/// <param name="IsDraw">האם הלוח התמלא ללא מנצח (תיקו).</param>
/// <param name="WinningLine">שלושת התאים המנצחים לצורך ציור קו הדגשה על ה-Canvas.</param>
public record GridMoveResult(
    bool Accepted,
    char? Winner,
    bool IsDraw,
    (int Row, int Col)[]? WinningLine);
