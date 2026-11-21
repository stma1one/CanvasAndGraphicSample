using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת ערכת צבעים (פלטה) בלתי-משתנה (Immutable) לציור צורות על ה-Canvas.
/// הבחירה ב-record מבטיחה השוואת ערכים אוטומטית ומונעת שינוי אקראי של צבעי הפלטה בזמן ריצה.
/// </summary>
/// <param name="Name">שם הפלטה להצגה למשתמש בעברית.</param>
/// <param name="BackgroundColor">צבע הרקע של משטח הציור.</param>
/// <param name="PrimaryShapeColor">צבע מילוי ראשי לצורות (מלבן / עיגול).</param>
/// <param name="AccentShapeColor">צבע מילוי משני להדגשת צורות נוספות (משולש / קו).</param>
/// <param name="StrokeColor">צבע קווי המתאר (Stroke) של הצורות.</param>
/// <param name="GridColor">צבע רשת הקואורדינטות ברקע.</param>
public record CanvasThemePalette(
    string Name,
    Color BackgroundColor,
    Color PrimaryShapeColor,
    Color AccentShapeColor,
    Color StrokeColor,
    Color GridColor);
