using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת אובייקט נופל יחיד על מגרש המשחק כטיפוס בלתי-משתנה (Immutable record).
/// בעזרת ביטוי <c>with</c> אנו יוצרים מצב חדש בכל פריים בלי לשנות מופעים קיימים במקום.
/// </summary>
/// <param name="Id">מזהה ייחודי לאובייקט.</param>
/// <param name="X">קואורדינטת X של מרכז האובייקט.</param>
/// <param name="Y">קואורדינטת Y של מרכז האובייקט.</param>
/// <param name="Radius">רדיוס האובייקט בפיקסלים.</param>
/// <param name="SpeedY">מהירות הנפילה בפיקסלים לכל פריים (Tick).</param>
/// <param name="Kind">סוג האובייקט (כוכב או פצצה).</param>
public record FallingItem(
    int Id,
    float X,
    float Y,
    float Radius,
    float SpeedY,
    FallingItemKind Kind)
{
    /// <summary>
    /// מחזירה את מלבן הגבולות (Hitbox / Bounding Box) של האובייקט לצורך בדיקת התנגשות (AABB).
    /// </summary>
    public RectF GetBounds() => new(X - Radius, Y - Radius, Radius * 2f, Radius * 2f);
}
