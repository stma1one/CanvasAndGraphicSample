using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Controls;

/// <summary>
/// מחלקת ציור המציגה גרף עמודות (Bar Chart) דינמי על גבי GraphicsView.
/// מדגימה לתלמידים כיצד לצייר תרשימי נתונים מותאמים אישית ללא חבילות חיצוניות.
/// </summary>
public class StatsBarChartDrawable : IDrawable
{
    private readonly GridAndChartsViewModel _viewModel;

    public StatsBarChartDrawable(GridAndChartsViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        var entries = _viewModel.ChartEntries;
        if (entries.Count == 0)
            return;

        float leftPad = 24f;
        float rightPad = 24f;
        float topPad = 24f;
        float bottomPad = 28f;
        float chartWidth = dirtyRect.Width - leftPad - rightPad;
        float chartHeight = dirtyRect.Height - topPad - bottomPad;
        if (chartWidth <= 20f || chartHeight <= 20f)
            return;

        // קו בסיס אופקי וקווי עזר
        canvas.StrokeColor = Color.FromArgb("#E2E8F0");
        canvas.StrokeSize = 1f;
        canvas.DrawLine(leftPad, topPad + chartHeight * 0.5f, leftPad + chartWidth, topPad + chartHeight * 0.5f);
        canvas.StrokeColor = Color.FromArgb("#94A3B8");
        canvas.StrokeSize = 1.5f;
        canvas.DrawLine(leftPad, topPad + chartHeight, leftPad + chartWidth, topPad + chartHeight);

        int maxValue = Math.Max(3, entries.Max(e => e.Value));
        float slotWidth = chartWidth / entries.Count;
        float barWidth = Math.Min(56f, slotWidth * 0.55f);

        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            float ratio = (float)entry.Value / maxValue;
            float barHeight = Math.Max(4f, ratio * chartHeight);
            float barX = leftPad + (i * slotWidth) + (slotWidth - barWidth) / 2f;
            float barY = topPad + chartHeight - barHeight;

            // עמודה מעוגלת
            canvas.FillColor = entry.BarColor;
            canvas.FillRoundedRectangle(barX, barY, barWidth, barHeight, 6f);

            // ערך מספרי מעל העמודה
            canvas.FontColor = Color.FromArgb("#0F172A");
            canvas.FontSize = 12f;
            canvas.DrawString(
                entry.Value.ToString(),
                barX,
                barY - 18f,
                barWidth,
                16f,
                HorizontalAlignment.Center,
                VerticalAlignment.Bottom);

            // תווית קטגוריה מתחת לקו הבסיס
            canvas.FontColor = Color.FromArgb("#475569");
            canvas.FontSize = 11f;
            canvas.DrawString(
                entry.Label,
                leftPad + i * slotWidth,
                topPad + chartHeight + 4f,
                slotWidth,
                20f,
                HorizontalAlignment.Center,
                VerticalAlignment.Top);
        }
    }
}
