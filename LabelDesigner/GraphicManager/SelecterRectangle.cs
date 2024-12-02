using DevExpress.DirectX.Common.Direct2D;
using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using System.Drawing.Drawing2D;
using System.Windows.Shapes;

namespace LabelDesigner.GraphicManager
{
    public class SelecterRectangle
    {
        private static PointF _startPoint { get; set; }
        private static PointF _lastPoint { get; set; }
        public static bool DrawSelect { get; set; }
        //public static IList<IGraphic> SelectedGraphics { get; set; } = new List<IGraphic>();


        public static void SetStartPoint(PointF point) => _startPoint = point;

        public static void SetLastPoint(PointF point) => _lastPoint = point;

        public static void Draw(Graphics g )
        {
            if (DrawSelect)
            {
                GraphicsPath path = RoundedRectanglePath.Get(getRectanlge().ToRectangle(), 5);
                using (Brush brush = new SolidBrush(Color.FromArgb(90, Color.SkyBlue)))
                {
                    g.FillPath(brush, path);
                }
            }
        }

        private static RectangleF getRectanlge()
        {
            float _x = Math.Min(_startPoint.X, _lastPoint.X);
            float _y = Math.Min(_startPoint.Y, _lastPoint.Y);
            float _width = Math.Abs(_startPoint.X - _lastPoint.X);
            float _height = Math.Abs(_startPoint.Y - _lastPoint.Y);
            return new RectangleF(_x, _y, _width, _height);
        }

        public static void Detect(IList<IGraphic> graphics )
        {
            if (DrawSelect)
            {
                RectangleF _rect = getRectanlge();
                graphics.ForEach(graph =>
                {
                    if (_rect.Cross(graph))
                    {
                        graph.IsSelected = true;
                        graph.UnderGrouping = true;
                        graph.SelectMode = SelectMode.Grouping;
                    }
                    else
                    {
                        graph.IsSelected = false;
                        graph.UnderGrouping = false;
                        graph.SelectMode = SelectMode.Single;
                    }
                });
            }
        }
    }

    public static class RectangleFExtension
    {
        public static bool Cross(this RectangleF rect , IGraphic graphic) 
        {
            if (graphic.DrawingMode == DrawingMode.Solid)
            {
                return rect.IntersectsWith(graphic.Boundry) && !(rect.X > graphic.Boundry.X && (rect.X + rect.Width) < (graphic.Boundry.X + graphic.Boundry.Width));
            }
            else { 
               return rect.IntersectsWith(graphic.Boundry); 
            }
        }
    }
}
