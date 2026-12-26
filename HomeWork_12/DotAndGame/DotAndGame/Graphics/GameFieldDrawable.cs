using DotAndGame.Shared;
using Microsoft.Maui.Graphics;

namespace DotAndGame.Graphics;

public class GameFieldDrawable : IDrawable
{
    public List<GamePoint> Points { get; } = new();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        foreach (var point in Points)
        {
            canvas.FillColor = Color.FromArgb(point.Color);
            float x = dirtyRect.X + point.X * dirtyRect.Width;
            float y = dirtyRect.Y + point.Y * dirtyRect.Height;
            canvas.FillCircle(x, y, 5);
        }
    }
}
