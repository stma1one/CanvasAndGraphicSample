using System.Globalization;
using System.Text;
using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// מימוש שירות החתימה הדיגיטלית: אימות איכות החתימה, חישוב מלבן תוחם וייצוא ל-SVG.
/// </summary>
public class SignatureService : ISignatureService
{
    private const int MinRequiredPoints = 12;
    private const float MinRequiredWidth = 40f;

    /// <inheritdoc />
    public SignatureValidationResult ValidateSignature(IReadOnlyList<DrawingStroke> strokes)
    {
        if (strokes is null || strokes.Count == 0)
        {
            return new SignatureValidationResult(false, "משטח החתימה ריק — אנא חתמו לפני השמירה.", 0, RectF.Zero);
        }

        int totalPoints = strokes.Sum(s => s.Points.Count);
        RectF bounds = CalculateBoundingBox(strokes);

        if (totalPoints < MinRequiredPoints)
        {
            return new SignatureValidationResult(
                false,
                $"החתימה קצרה מדי ({totalPoints} נקודות מתוך {MinRequiredPoints} נדרשות).",
                totalPoints,
                bounds);
        }

        if (bounds.Width < MinRequiredWidth)
        {
            return new SignatureValidationResult(
                false,
                "החתימה צרה מדי — אנא חתמו בצורה ברורה לרוחב הקו.",
                totalPoints,
                bounds);
        }

        return new SignatureValidationResult(
            true,
            $"חתימה תקינה! ({strokes.Count} משיכות, {totalPoints} נקודות).",
            totalPoints,
            bounds);
    }

    /// <inheritdoc />
    public RectF CalculateBoundingBox(IReadOnlyList<DrawingStroke> strokes)
    {
        if (strokes is null || strokes.Count == 0)
            return RectF.Zero;

        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.MinValue;
        float maxY = float.MinValue;
        bool hasAnyPoint = false;

        foreach (var stroke in strokes)
        {
            foreach (var pt in stroke.Points)
            {
                hasAnyPoint = true;
                if (pt.X < minX) minX = pt.X;
                if (pt.Y < minY) minY = pt.Y;
                if (pt.X > maxX) maxX = pt.X;
                if (pt.Y > maxY) maxY = pt.Y;
            }
        }

        return hasAnyPoint
            ? new RectF(minX, minY, maxX - minX, maxY - minY)
            : RectF.Zero;
    }

    /// <inheritdoc />
    public string ExportSignatureSvg(IReadOnlyList<DrawingStroke> strokes, float canvasWidth, float canvasHeight)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine(
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {canvasWidth.ToString("0.##", inv)} {canvasHeight.ToString("0.##", inv)}\">");

        foreach (var stroke in strokes)
        {
            if (stroke.Points.Count == 0)
                continue;

            string hex = stroke.StrokeColor.ToHex();
            string width = stroke.StrokeSize.ToString("0.##", inv);
            var d = new StringBuilder();

            PointF first = stroke.Points[0];
            d.Append($"M {first.X.ToString("0.##", inv)} {first.Y.ToString("0.##", inv)}");
            for (int i = 1; i < stroke.Points.Count; i++)
            {
                PointF p = stroke.Points[i];
                d.Append($" L {p.X.ToString("0.##", inv)} {p.Y.ToString("0.##", inv)}");
            }

            sb.AppendLine(
                $"  <path d=\"{d}\" fill=\"none\" stroke=\"{hex}\" stroke-width=\"{width}\" stroke-linecap=\"round\" stroke-linejoin=\"round\" />");
        }

        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    /// <inheritdoc />
    public async Task<string> SaveSignatureSvgAsync(
        string signerName,
        IReadOnlyList<DrawingStroke> strokes,
        float canvasWidth,
        float canvasHeight)
    {
        string safeName = new string(
            signerName.Trim().Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray());
        if (string.IsNullOrWhiteSpace(safeName))
            safeName = "signature";

        string fileName = $"sig_{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.svg";
        string fullPath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        string svgContent = ExportSignatureSvg(strokes, canvasWidth, canvasHeight);

        await File.WriteAllTextAsync(fullPath, svgContent);
        return fullPath;
    }
}
