using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// חוזה לשירות האימות, חישוב הגבולות והייצוא של חתימות דיגיטליות וציור חופשי.
/// </summary>
public interface ISignatureService
{
    /// <summary>
    /// בודקת האם אוסף המשיכות מהווה חתימה תקינה (מספיק נקודות ורוחב מינימלי).
    /// </summary>
    SignatureValidationResult ValidateSignature(IReadOnlyList<DrawingStroke> strokes);

    /// <summary>
    /// מחשבת את המלבן התוחם (Bounding Box) של כל הנקודות בחתימה.
    /// </summary>
    RectF CalculateBoundingBox(IReadOnlyList<DrawingStroke> strokes);

    /// <summary>
    /// ממירה את משיכות החתימה למחרוזת וקטורית בתקן SVG (ניתן לשמירה או שיתוף).
    /// </summary>
    string ExportSignatureSvg(IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight);

    /// <summary>
    /// שומרת את החתימה לקובץ SVG בתיקיית הנתונים של האפליקציה באופן אסינכרוני.
    /// </summary>
    Task<string> SaveSignatureSvgAsync(string signerName, IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight);
}
