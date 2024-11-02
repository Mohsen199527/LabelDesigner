using System.Drawing.Drawing2D;
namespace LabelDesigner.GraphicManager
{
    public class ShadowRectangle
    {
        public static void Do(Graphics g, PointF point, float zoomFactor, int Width, int Height)
        {
            Rectangle rect = new Rectangle((int)point.X, (int)point.Y, (int)(Width / zoomFactor), (int)(Height / zoomFactor));
            Rectangle rect1 = new Rectangle((int)point.X, (int)point.Y, (int)(Width / zoomFactor), (int)(Height / zoomFactor));
            GraphicsPath path = RoundedRectanglePath.Get(rect, (int)(2 / zoomFactor) <= 0 ? 1 : (int)(2 / zoomFactor));
            using (Brush brush = new SolidBrush(Color.FromArgb(150,Color.Black)))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
