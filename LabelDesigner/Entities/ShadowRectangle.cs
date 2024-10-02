using LabelDesigner.Components;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Entities
{
    public class ShadowRectangle
    {
        public static void Do(Graphics g , PointF point , float zoomFactor , int Width    , int Height )
        {
            Rectangle rect = new Rectangle((int)(point.X), (int)(point.Y), (int)(Width / zoomFactor), (int)(Height / zoomFactor));
            GraphicsPath path = RoundedRectanglePath.Get(rect, (int)(2 / zoomFactor) <= 0 ? 1 : (int)(2 / zoomFactor));
            using (Brush brush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
