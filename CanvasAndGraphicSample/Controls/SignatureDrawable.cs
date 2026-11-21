using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Controls;

/// <summary>
/// מחלקת ציור המממשת <see cref="IDrawable"/> עבור לוח החתימה הדיגיטלית.
/// מציירת קו חתימה מקווקו ואת כל משיכות העט (<see cref="PathF"/>) שנאספו ב-ViewModel.
/// </summary>
public class SignatureDrawable : IDrawable
{
    private readonly SignatureViewModel _viewModel;

    /// <summary>
    /// מקבלת את ה-ViewModel כדי לקרוא את רשימת המשיכות (Strokes) בזמן הציור.
    /// </summary>
    public SignatureDrawable(SignatureViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // 1. רקע לבן נקי של כרטיס החתימה
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        // 2. קו מנחה מקווקו בתחתית האזור לציון מקום החתימה
        float baselineY = dirtyRect.Height * 0.78f;
        canvas.SaveState();
        canvas.StrokeColor = Color.FromArgb("#CBD5E1");
        canvas.StrokeSize = 1.5f;
        canvas.StrokeDashPattern = [6f, 4f];
        canvas.DrawLine(20f, baselineY, dirtyRect.Width - 20f, baselineY);

        canvas.FontColor = Color.FromArgb("#94A3B8");
        canvas.FontSize = 14f;
        canvas.DrawString("X", 20f, baselineY - 22f, 20f, 20f, HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.RestoreState();

        // 3. ציור כל משיכת עט באמצעות PathF עם פינות וקצוות מעוגלים
        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeLineJoin = LineJoin.Round;

        foreach (var stroke in _viewModel.Strokes)
        {
            if (stroke.Points.Count == 0)
                continue;

            if (stroke.Points.Count == 1)
            {
                canvas.FillColor = stroke.StrokeColor;
                canvas.FillCircle(stroke.Points[0], stroke.StrokeSize / 2f);
                continue;
            }

            var path = new PathF();
            path.MoveTo(stroke.Points[0]);
            for (int i = 1; i < stroke.Points.Count; i++)
            {
                path.LineTo(stroke.Points[i]);
            }

            canvas.StrokeColor = stroke.StrokeColor;
            canvas.StrokeSize = stroke.StrokeSize;
            canvas.DrawPath(path);
        }
    }
}
