using System.Drawing;
using System.Drawing.Drawing2D;

namespace StayEase.Helpers
{
    public static class GraphicsExtensions
    {
        public static void DrawRoundedRectangle(this Graphics g,
            Pen pen, float x, float y, float width, float height, float radius)
        {
            var path = new GraphicsPath();
            path.AddArc(x, y, radius, radius, 180, 90);
            path.AddArc(x + width - radius, y, radius, radius, 270, 90);
            path.AddArc(x + width - radius, y + height - radius, radius, radius, 0, 90);
            path.AddArc(x, y + height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            g.DrawPath(pen, path);
        }
    }
}