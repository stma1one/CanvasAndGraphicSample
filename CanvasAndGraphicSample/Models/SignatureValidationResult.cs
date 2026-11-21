using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// תוצאת אימות (Validation) של חתימה דיגיטלית: האם היא תקינה, הודעת הסבר, מספר נקודות ומלבן תוחם.
/// </summary>
/// <param name="IsValid">האם החתימה עמדה בתנאי הסף (מספר נקודות ורוחב מינימלי).</param>
/// <param name="Message">הודעה ברורה בעברית להצגה למשתמש.</param>
/// <param name="TotalPoints">סך הנקודות שנאספו בכל המשיכות.</param>
/// <param name="BoundingBox">המלבן הקטן ביותר (RectF) התוחם את כל החתימה.</param>
public record SignatureValidationResult(
    bool IsValid,
    string Message,
    int TotalPoints,
    RectF BoundingBox);
