using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Controls;

/// <summary>
/// מחלקת הציור של מגרש המשחק (שלב 3).
/// קוראת את מיקום השחקן והאובייקטים הנופלים מה-GameViewModel ומציירת פריים נקי על ICanvas.
/// </summary>
public class GameCanvasDrawable : IDrawable
{
    private readonly GameViewModel _viewModel;

    public GameCanvasDrawable(GameViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // 1. רקע שמי לילה כהה למשחק
        canvas.FillColor = Color.FromArgb("#0F172A");
        canvas.FillRectangle(dirtyRect);

        // 2. נקודות רקע עדינות (כוכבים רחוקים)
        canvas.FillColor = Color.FromArgb("#334155");
        for (int i = 0; i < 18; i++)
        {
            float sx = ((i * 73) % Math.Max(1, (int)dirtyRect.Width));
            float sy = ((i * 97) % Math.Max(1, (int)dirtyRect.Height));
            canvas.FillCircle(sx, sy, 1.8f);
        }

        // 3. ציור האובייקטים הנופלים (כוכבים ופצצות)
        foreach (var item in _viewModel.Items)
        {
            if (item.Kind == FallingItemKind.Star)
            {
                DrawStar(canvas, item.X, item.Y, item.Radius);
            }
            else
            {
                DrawBomb(canvas, item.X, item.Y, item.Radius);
            }
        }

        // 4. ציור מחבט השחקן בתחתית המסך
        RectF player = _viewModel.PlayerRect;
        canvas.FillColor = Color.FromArgb("#38BDF8");
        canvas.FillRoundedRectangle(player, 9f);
        canvas.StrokeColor = Colors.White;
        canvas.StrokeSize = 2f;
        canvas.DrawRoundedRectangle(player, 9f);

        // 5. שכבת GAME OVER במידת הצורך
        if (_viewModel.IsGameOver)
        {
            canvas.FillColor = Color.FromArgb("#CC0F172A");
            canvas.FillRectangle(dirtyRect);

            canvas.FontColor = Color.FromArgb("#F87171");
            canvas.FontSize = 30f;
            canvas.DrawString(
                "GAME OVER",
                0,
                dirtyRect.Height / 2f - 30f,
                dirtyRect.Width,
                40f,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);

            canvas.FontColor = Colors.White;
            canvas.FontSize = 18f;
            canvas.DrawString(
                $"Final Score: {_viewModel.Score}",
                0,
                dirtyRect.Height / 2f + 16f,
                dirtyRect.Width,
                30f,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);
        }
    }

    private static void DrawStar(ICanvas canvas, float cx, float cy, float outerRadius)
    {
        float innerRadius = outerRadius * 0.45f;
        var path = new PathF();

        for (int i = 0; i < 10; i++)
        {
            double angle = -Math.PI / 2.0 + i * (Math.PI / 5.0);
            float r = (i % 2 == 0) ? outerRadius : innerRadius;
            float px = cx + (float)(Math.Cos(angle) * r);
            float py = cy + (float)(Math.Sin(angle) * r);

            if (i == 0)
                path.MoveTo(px, py);
            else
                path.LineTo(px, py);
        }
        path.Close();

        canvas.FillColor = Color.FromArgb("#FACC15");
        canvas.FillPath(path);
        canvas.StrokeColor = Color.FromArgb("#CA8A04");
        canvas.StrokeSize = 1.5f;
        canvas.DrawPath(path);
    }

    private static void DrawBomb(ICanvas canvas, float cx, float cy, float radius)
    {
        canvas.FillColor = Color.FromArgb("#DC2626");
        canvas.FillCircle(cx, cy, radius * 0.85f);
        canvas.StrokeColor = Color.FromArgb("#FCA5A5");
        canvas.StrokeSize = 2f;
        canvas.DrawCircle(cx, cy, radius * 0.85f);

        // פתיל קטן בראש הפצצה
        canvas.StrokeColor = Color.FromArgb("#FDE047");
        canvas.StrokeSize = 2.5f;
        canvas.DrawLine(cx, cy - radius * 0.85f, cx + 5f, cy - radius * 1.25f);
    }
}
