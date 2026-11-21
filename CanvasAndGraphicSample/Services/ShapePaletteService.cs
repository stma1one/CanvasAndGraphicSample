using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// מימוש שירות ערכות הצבעים וחישוב עובי הקו עבור מסך הצורות הבסיסיות.
/// </summary>
public class ShapePaletteService : IShapePaletteService
{
    private readonly IReadOnlyList<CanvasThemePalette> _palettes;

    /// <inheritdoc />
    public float MinStrokeSize => 1f;

    /// <inheritdoc />
    public float MaxStrokeSize => 10f;

    /// <summary>
    /// מאתחלת את השירות עם שלוש פלטות צבעים בעלות ניגודיות גבוהה לקריאות מיטבית.
    /// </summary>
    public ShapePaletteService()
    {
        _palettes =
        [
            new CanvasThemePalette(
                Name: "ים ותכלת",
                BackgroundColor: Color.FromArgb("#F0F9FF"),
                PrimaryShapeColor: Color.FromArgb("#2563EB"),
                AccentShapeColor: Color.FromArgb("#0EA5E9"),
                StrokeColor: Color.FromArgb("#1E3A8A"),
                GridColor: Color.FromArgb("#CBD5E1")),
            new CanvasThemePalette(
                Name: "שקיעה חמה",
                BackgroundColor: Color.FromArgb("#FFF7ED"),
                PrimaryShapeColor: Color.FromArgb("#EA580C"),
                AccentShapeColor: Color.FromArgb("#F59E0B"),
                StrokeColor: Color.FromArgb("#7C2D12"),
                GridColor: Color.FromArgb("#FED7AA")),
            new CanvasThemePalette(
                Name: "יער וטבע",
                BackgroundColor: Color.FromArgb("#F0FDF4"),
                PrimaryShapeColor: Color.FromArgb("#16A34A"),
                AccentShapeColor: Color.FromArgb("#14B8A6"),
                StrokeColor: Color.FromArgb("#14532D"),
                GridColor: Color.FromArgb("#BBF7D0"))
        ];
    }

    /// <inheritdoc />
    public IReadOnlyList<CanvasThemePalette> GetPalettes() => _palettes;

    /// <inheritdoc />
    public float ClampStrokeSize(float requestedSize)
    {
        return Math.Clamp(requestedSize, MinStrokeSize, MaxStrokeSize);
    }
}
