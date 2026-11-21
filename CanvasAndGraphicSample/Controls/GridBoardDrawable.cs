using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Controls;

/// <summary>
/// מחלקת ציור עבור לוח משחק המשבצות (3x3 איקס-עיגול) על ICanvas.
/// מחשבת מלבן ריבועי ממורכז (BoardBounds) ומציירת קווי רשת, X, O וקו ניצחון.
/// </summary>
public class GridBoardDrawable : IDrawable
{
    private readonly GridAndChartsViewModel _viewModel;

    /// <summary>המלבן הריבועי האחרון שבו צויר הלוח — משמש למיפוי מדויק של נקודת המגע.</summary>
    public RectF LastBoardBounds { get; private set; } = RectF.Zero;

    public GridBoardDrawable(GridAndChartsViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Color.FromArgb("#F8FAFC");
        canvas.FillRectangle(dirtyRect);

        float margin = 16f;
        float size = Math.Min(dirtyRect.Width, dirtyRect.Height) - margin * 2f;
        if (size <= 20f)
            return;

        float left = (dirtyRect.Width - size) / 2f;
        float top = (dirtyRect.Height - size) / 2f;
        var board = new RectF(left, top, size, size);
        LastBoardBounds = board;

        float cell = size / 3f;

        // 1. רקע לבן מעוגל ללוח
        canvas.FillColor = Colors.White;
        canvas.FillRoundedRectangle(board, 14f);
        canvas.StrokeColor = Color.FromArgb("#CBD5E1");
        canvas.StrokeSize = 2f;
        canvas.DrawRoundedRectangle(board, 14f);

        // 2. קווי רשת 3x3
        canvas.StrokeColor = Color.FromArgb("#94A3B8");
        canvas.StrokeSize = 3f;
        for (int i = 1; i < 3; i++)
        {
            canvas.DrawLine(left + cell * i, top + 8f, left + cell * i, top + size - 8f);
            canvas.DrawLine(left + 8f, top + cell * i, left + size - 8f, top + cell * i);
        }

        // 3. ציור X ו-O בתוך כל משבצת
        canvas.StrokeLineCap = LineCap.Round;
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                char mark = _viewModel.GetCell(r, c);
                if (mark == '\0')
                    continue;

                float pad = cell * 0.22f;
                float x1 = left + c * cell + pad;
                float y1 = top + r * cell + pad;
                float x2 = left + (c + 1) * cell - pad;
                float y2 = top + (r + 1) * cell - pad;

                if (mark == 'X')
                {
                    canvas.StrokeColor = Color.FromArgb("#2563EB");
                    canvas.StrokeSize = 6f;
                    canvas.DrawLine(x1, y1, x2, y2);
                    canvas.DrawLine(x2, y1, x1, y2);
                }
                else
                {
                    canvas.StrokeColor = Color.FromArgb("#EA580C");
                    canvas.StrokeSize = 6f;
                    canvas.DrawEllipse(x1, y1, x2 - x1, y2 - y1);
                }
            }
        }

        // 4. קו הדגשה ירוק על שלישיית הניצחון
        if (_viewModel.WinningLine is { Length: 3 } win)
        {
            var start = win[0];
            var end = win[2];
            float sx = left + (start.Col + 0.5f) * cell;
            float sy = top + (start.Row + 0.5f) * cell;
            float ex = left + (end.Col + 0.5f) * cell;
            float ey = top + (end.Row + 0.5f) * cell;

            canvas.StrokeColor = Color.FromArgb("#16A34A");
            canvas.StrokeSize = 8f;
            canvas.DrawLine(sx, sy, ex, ey);
        }
    }
}
