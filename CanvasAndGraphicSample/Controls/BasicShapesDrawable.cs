using CanvasAndGraphicSample.ViewModels;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Controls;

/// <summary>
/// מחלקת ציור המממשת את <see cref="IDrawable"/> ומציירת צורות 2D בסיסיות על ה-ICanvas:
/// רשת קואורדינטות, קו אלכסוני, מלבן מעוגל, עיגול (אליפסה), משולש באמצעות PathF וטקסט.
/// </summary>
public class BasicShapesDrawable : IDrawable
{
    private readonly BasicShapesViewModel _viewModel;

    /// <summary>
    /// מקבלת את ה-ViewModel כדי לקרוא ממנו את ההגדרות (צבעים, עובי קו, רשת ומילוי) בעת הציור.
    /// </summary>
    /// <param name="viewModel">ה-ViewModel המנהל את מצב המסך.</param>
    public BasicShapesDrawable(BasicShapesViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    /// <summary>
    /// מופעלת אוטומטית על ידי GraphicsView בכל פעם שיש צורך לצייר מחדש את המסך.
    /// </summary>
    /// <param name="canvas">משטח הציור הדו-ממדי.</param>
    /// <param name="dirtyRect">מלבן הגבולות (רוחב וגובה) של אזור הציור.</param>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var palette = _viewModel.SelectedPalette;

        // 1. צביעת הרקע של כל אזור ה-Canvas
        canvas.FillColor = palette.BackgroundColor;
        canvas.FillRectangle(dirtyRect);

        // 2. ציור רשת קואורדינטות אופציונלית להמחשת ציר X (ימינה) וציר Y (למטה)
        if (_viewModel.ShowGrid)
        {
            DrawCoordinateGrid(canvas, dirtyRect, palette.GridColor, palette.StrokeColor);
        }

        // הגדרות קו מתאר כלליות לצורות
        canvas.StrokeColor = palette.StrokeColor;
        canvas.StrokeSize = _viewModel.StrokeSize;

        float padding = 24f;
        float colWidth = (dirtyRect.Width - padding * 3) / 2f;
        float rowHeight = (dirtyRect.Height - padding * 3 - 28f) / 2f;
        float topOffset = 28f;

        // 3. מלבן עם פינות מעוגלות (פינה שמאלית עליונה)
        var roundedRect = new RectF(padding, topOffset + padding, colWidth, rowHeight);
        if (_viewModel.ShowFill)
        {
            canvas.FillColor = palette.PrimaryShapeColor;
            canvas.FillRoundedRectangle(roundedRect, 16f);
        }
        canvas.DrawRoundedRectangle(roundedRect, 16f);
        DrawShapeCaption(canvas, "RoundedRect", roundedRect, palette.StrokeColor);

        // 4. עיגול / אליפסה (פינה ימנית עליונה)
        float circleSize = Math.Min(colWidth, rowHeight);
        float circleX = padding * 2 + colWidth + (colWidth - circleSize) / 2f;
        float circleY = topOffset + padding + (rowHeight - circleSize) / 2f;
        var circleRect = new RectF(circleX, circleY, circleSize, circleSize);
        if (_viewModel.ShowFill)
        {
            canvas.FillColor = palette.AccentShapeColor;
            canvas.FillEllipse(circleRect);
        }
        canvas.DrawEllipse(circleRect);
        DrawShapeCaption(canvas, "Ellipse", circleRect, palette.StrokeColor);

        // 5. משולש בעזרת PathF (פינה שמאלית תחתונה)
        float triLeft = padding;
        float triTop = topOffset + padding * 2 + rowHeight;
        var trianglePath = new PathF();
        trianglePath.MoveTo(triLeft + colWidth / 2f, triTop);
        trianglePath.LineTo(triLeft + colWidth, triTop + rowHeight);
        trianglePath.LineTo(triLeft, triTop + rowHeight);
        trianglePath.Close();

        if (_viewModel.ShowFill)
        {
            canvas.FillColor = palette.AccentShapeColor;
            canvas.FillPath(trianglePath);
        }
        canvas.DrawPath(trianglePath);
        DrawShapeCaption(canvas, "PathF (Triangle)", new RectF(triLeft, triTop, colWidth, rowHeight), palette.StrokeColor);

        // 6. קו ישר + נקודות קצה (פינה ימנית תחתונה)
        float lineLeft = padding * 2 + colWidth;
        float lineTop = topOffset + padding * 2 + rowHeight;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawLine(lineLeft + 10f, lineTop + rowHeight - 16f, lineLeft + colWidth - 10f, lineTop + 16f);

        canvas.FillColor = palette.PrimaryShapeColor;
        canvas.FillCircle(lineLeft + 10f, lineTop + rowHeight - 16f, 6f);
        canvas.FillCircle(lineLeft + colWidth - 10f, lineTop + 16f, 6f);
        DrawShapeCaption(canvas, "DrawLine", new RectF(lineLeft, lineTop, colWidth, rowHeight), palette.StrokeColor);
    }

    private static void DrawCoordinateGrid(ICanvas canvas, RectF dirtyRect, Color gridColor, Color labelColor)
    {
        const float step = 40f;
        canvas.SaveState();
        canvas.StrokeColor = gridColor;
        canvas.StrokeSize = 1f;

        for (float x = step; x < dirtyRect.Width; x += step)
        {
            canvas.DrawLine(x, 0, x, dirtyRect.Height);
        }

        for (float y = step; y < dirtyRect.Height; y += step)
        {
            canvas.DrawLine(0, y, dirtyRect.Width, y);
        }

        // סימון ראשית הצירים (0,0) בפינה השמאלית העליונה
        canvas.FontColor = labelColor;
        canvas.FontSize = 11f;
        canvas.DrawString("(0,0) X →", 8f, 4f, 110f, 20f, HorizontalAlignment.Left, VerticalAlignment.Top);
        canvas.RestoreState();
    }

    private static void DrawShapeCaption(ICanvas canvas, string caption, RectF bounds, Color textColor)
    {
        canvas.SaveState();
        canvas.FontColor = textColor;
        canvas.FontSize = 12f;
        canvas.DrawString(
            caption,
            bounds.X,
            bounds.Bottom + 2f,
            bounds.Width,
            18f,
            HorizontalAlignment.Center,
            VerticalAlignment.Top);
        canvas.RestoreState();
    }
}
