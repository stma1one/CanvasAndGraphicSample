using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Models;

/// <summary>
/// מייצגת עמודה בודדת בגרף העמודות המצויר על ה-Canvas.
/// </summary>
/// <param name="Label">תווית העמודה (למשל "X", "O", "תיקו").</param>
/// <param name="Value">הערך המספרי המיוצג בגובה העמודה.</param>
/// <param name="BarColor">צבע העמודה בגרף.</param>
public record BarChartEntry(string Label, int Value, Color BarColor);
