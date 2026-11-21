using CanvasAndGraphicSample.Models;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// חוזה (ממשק) לשירות המספק ערכות צבעים ולוגיקת גבולות עובי קו עבור מסך הצורות הבסיסיות.
/// שימוש בממשק מאפשר הזרקת תלויות (DI) ובדיקות יחידה (Unit Tests) מבודדות.
/// </summary>
public interface IShapePaletteService
{
    /// <summary>
    /// מחזירה את רשימת ערכות הצבעים הזמינות למשטח הציור.
    /// </summary>
    IReadOnlyList<CanvasThemePalette> GetPalettes();

    /// <summary>
    /// מגבילה את עובי הקו לטווח חוקי בין ערך מינימלי לערך מקסימלי.
    /// </summary>
    /// <param name="requestedSize">עובי הקו המבוקש בפיקסלים.</param>
    /// <returns>עובי קו תקין בתוך הטווח המותר.</returns>
    float ClampStrokeSize(float requestedSize);

    /// <summary>
    /// עובי הקו המינימלי המותר.
    /// </summary>
    float MinStrokeSize { get; }

    /// <summary>
    /// עובי הקו המקסימלי המותר.
    /// </summary>
    float MaxStrokeSize { get; }
}
