using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת משיכת מכחול / עט רציפה אחת על גבי ה-Canvas (מרגע נגיעה ועד הרמת האצבע).
/// </summary>
public class DrawingStroke
{
    private const float MinPointDistance = 1.5f;
    private readonly List<PointF> _points = [];

    /// <summary>צבע הקו של משיכה זו.</summary>
    public Color StrokeColor { get; }

    /// <summary>עובי הקו בפיקסלים.</summary>
    public float StrokeSize { get; }

    /// <summary>אוסף הנקודות (לקריאה בלבד) המרכיבות את הקו.</summary>
    public IReadOnlyList<PointF> Points => _points;

    /// <summary>
    /// יוצרת משיכה חדשה עם צבע, עובי ונקודת התחלה.
    /// </summary>
    public DrawingStroke(Color strokeColor, float strokeSize, PointF startPoint)
    {
        StrokeColor = strokeColor;
        StrokeSize = strokeSize;
        _points.Add(startPoint);
    }

    /// <summary>
    /// מוסיפה נקודה חדשה למשיכה רק אם היא רחוקה מספיק מהנקודה הקודמת,
    /// כדי לשמור על ביצועים חלקים וזיכרון נקי.
    /// </summary>
    /// <param name="nextPoint">הנקודה החדשה ממסך המגע.</param>
    /// <returns><c>true</c> אם הנקודה נוספה; אחרת <c>false</c>.</returns>
    public bool TryAddPoint(PointF nextPoint)
    {
        if (_points.Count == 0)
        {
            _points.Add(nextPoint);
            return true;
        }

        PointF last = _points[^1];
        float dx = nextPoint.X - last.X;
        float dy = nextPoint.Y - last.Y;
        if ((dx * dx) + (dy * dy) < MinPointDistance * MinPointDistance)
        {
            return false;
        }

        _points.Add(nextPoint);
        return true;
    }
}
