using System.Diagnostics;
using System.Drawing.Drawing2D;
namespace LabelDesigner.Entities
{
    public class cText : 
        IGraphic,
        IHandles,
        IText,
        IRectangle
    {

        public event EventHandler<PointF>? TextChangeEventHandler;

        private string? text;
        private float width = 0;
        private float height = 0;
        private bool isSelected;

        private PointF leftTopPoint;
        private PointF rightTopPoint;
        private PointF rightBottomPoint;
        private PointF leftBottomPoint;
        private PointF offset;
        private PointF previusPoint;
        private float rotateDegree;
        public float Width { get => ((Text?.Length ?? 0) * 12f) * (FontSize / 16.0f); set => width = value; }
        public float Height { get => 24 * (FontSize / 16.0f); set => height = value; }
        public bool IsSelected { get => isSelected; set => isSelected = value; }
        public PointF PreviusPoint
        {
            get
            {
                return previusPoint;
            }
            set
            {
                if (previusPoint.X != value.X || previusPoint.Y != value.Y)
                {
                    previusPoint = value;
                }
            }
        }
        public PointF Offset
        {
            get
            {
                return offset;
            }
            set
            {
                if (offset.X != value.X || offset.Y != value.Y)
                {
                    offset = value;
                }
            }
        }
        public Anchor Anchor { get; set; }
        public Mode Mode { get; set; }
        public IList<Handle> Handles { get; set; } = new List<Handle>();
        public string? Text { get => text ?? ""; set => text = value; }
        public float RotateDegree
        {
            get
            {
                return rotateDegree;
            }
            set
            {
                if (rotateDegree != value)
                {
                    rotateDegree = value;
                }
            }
        }
        public PointF LeftTopPoint { get => leftTopPoint; set => leftTopPoint = value; }
        public PointF LeftBottomPoint { get => leftBottomPoint; set => leftBottomPoint = value; }
        public PointF RightTopPoint { get => rightTopPoint; set => rightTopPoint = value; }
        public PointF RightBottomPoint { get => rightBottomPoint; set => rightBottomPoint = value; }
        public PointF Center => new PointF(
                                            LeftTopPoint.X + Width / 2,
                                            LeftTopPoint.Y + Height / 2);

        public bool IsSingleLine => LineMode == LineModes.SingleLine;

        public LineModes LineMode { get; set; }
        public float FontSize { get; set; } = 18;
        public string FontFamily { get; set; } = "Tahoma";

        public cText(string? text, PointF startPoint, LineModes lineMode = LineModes.SingleLine)
        {
            this.Text = $"{text} {index}";
            this.LeftTopPoint = startPoint;
            this.LineMode = lineMode;
            RightTopPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y + Height);
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + Height);
            index++;
        }
        public cText()
        {
            this.Text = $"Sample Text {index}";
            this.LeftTopPoint = new PointF(0, 0);
            this.LineMode = LineModes.SingleLine;
            RightTopPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y + Height);
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + Height);
        }
        public cText(PointF startPoint)
        {
            this.Text = $"Sample Text {index}";
            this.LeftTopPoint = startPoint;
            this.LineMode = LineModes.SingleLine;
            Width = 150; Height = 50;
            RightTopPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y + Height);
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + Height);
            index++;
        }

        public bool Contains(PointF p)
        {
            IsSelected = IsNearPoint(p);
            if (Handles is not null)
            {
                if (Handles.LastOrDefault(n => n.Rect.IsEntered(LeftTopPoint, (float)RotateDegree, p)) is Handle hndl)
                {
                    this.Mode = Mode.Rotate;
                    Anchor = hndl.Anchor;
                    IsSelected = true;
                }
                else
                {
                    this.Mode = Mode.Move;
                }
            }
            return IsSelected;
        }
        PointF ltp, rtp, lbp, rbp;
        private bool IsNearPoint(PointF p)
        {
            ltp = LeftTopPoint;
            rtp = rightTopPoint.RotatePoint(leftTopPoint, (float)RotateDegree);
            lbp = leftBottomPoint.RotatePoint(leftTopPoint, (float)RotateDegree);
            rbp = rightBottomPoint.RotatePoint(leftTopPoint, (float)RotateDegree);
            bool isNearEdge =
                IsNear(p, ltp, rtp) ||
                IsNear(p, ltp, lbp) ||
                IsNear(p, rtp, rbp) ||
                IsNear(p, lbp, rbp);
            bool isWithinBounds = IsWithin(new List<PointF>()
            {
            ltp , rtp , rbp , lbp
            }, p);
            return isWithinBounds || isNearEdge;
        }

        private bool IsWithin(List<PointF> points, PointF point)
        {
            int n = points.Count;
            bool inside = false;

            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double xi = points[i].X, yi = points[i].Y;
                double xj = points[j].X, yj = points[j].Y;

                bool intersect = ((yi > point.Y) != (yj > point.Y)) &&
                                 (point.X < (xj - xi) * (point.Y - yi) / (yj - yi) + xi);

                if (intersect)
                    inside = !inside;
            }

            return inside;
        }

        public static int index = 0;
        public IGraphic Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using (Brush brush = new SolidBrush(Color.Red))
            {
                //Rectangle _rect = new Rectangle(startPoint.X , startPoint.Y , Width , Height);
                //RectangleF _rect = new RectangleF(leftTopPoint.RotatePoint(leftTopPoint.Center(Width, Height), (float)RotateDegree), new SizeF(Width, Height));
                RectangleF _rect = new RectangleF(LeftTopPoint, new SizeF(Width, Height));
                // Calculate the center of the rectangle
                //PointF center = new PointF(_rect.Left + _rect.Width / 2f, _rect.Top + _rect.Height / 2f);
                PointF center = LeftTopPoint;
                var _state = g.Save();
                // Translate to the center, rotate, then translate back
                //g.TranslateTransform(center.X, center.Y);
                //g.RotateTransform((float)RotateDegree);
                //g.TranslateTransform(-center.X, -center.Y);

                g.TranslateTransform(LeftTopPoint.X, LeftTopPoint.Y);
                g.RotateTransform(RotateDegree);
                g.TranslateTransform(-LeftTopPoint.X, -LeftTopPoint.Y);
                //var x = RotatePoint(LeftTopPoint.X, LeftTopPoint.Y, RotateDegree , Width , Height);
                g.DrawString(Text, new Font(FontFamily, FontSize, FontStyle.Bold), brush,
                  LeftTopPoint);

                //g.DrawLine(new Pen(new SolidBrush(Color.Black), 1f), ltp, rtp);
                //g.DrawLine(new Pen(new SolidBrush(Color.Red), 1f), rtp, rbp);
                //g.DrawLine(new Pen(new SolidBrush(Color.Black), 1f), rbp, lbp);
                //g.DrawLine(new Pen(new SolidBrush(Color.Red), 1f), lbp, ltp);

                //g.DrawLine(new Pen(new SolidBrush(Color.Black), 1f), LeftTopPoint, RightTopPoint);
                //g.DrawLine(new Pen(new SolidBrush(Color.Red), 1f), RightTopPoint, RightBottomPoint);
                //g.DrawLine(new Pen(new SolidBrush(Color.Black), 1f), RightBottomPoint, LeftBottomPoint);
                //g.DrawLine(new Pen(new SolidBrush(Color.Red), 1f), LeftBottomPoint, LeftTopPoint);


                //g.DrawLine(new Pen(new SolidBrush(Color.Blue), 1f), FixedPoint, center);
                //g.DrawLine(new Pen(new SolidBrush(Color.DarkOrange), 1f), LeftTopPoint, center);
                if (IsSelected)
                {
                    DrawRectangleAroundLine(g);
                    g.FillEllipse(new SolidBrush(Color.Green), new Rectangle(new Point((int)(center.X - 2.5), (int)(center.Y - 2.5)), new Size(5, 5)));
                    DrawHandles(g);
                }
                g.Restore(_state);
            }
            return this;
        }

        private bool IsNear(PointF p, PointF p1, PointF p2)
        {
            Debug.WriteLine($"{p} p1:{p1} p2{p2}");
            const double tolerance = 3;
            double distance = Math.Abs((p2.Y - p1.Y) * p.X - (p2.X - p1.X) * p.Y + p2.X * p1.Y - p2.Y * p1.X) /
                              Math.Sqrt(Math.Pow(p2.Y - p1.Y, 2) + Math.Pow(p2.X - p1.X, 2));
            Debug.WriteLine(distance);
            var isWithinBounds =
                ((p1.Y - 3 <= p.Y && p2.Y + 3 >= p.Y) || (p1.Y + 3 >= p.Y && p2.Y - 3 <= p.Y)) && ((p1.X - 3 <= p.X && p2.X + 3 >= p.X) || (p1.X + 3 >= p.X && p2.X - 3 <= p.X));
            return (distance <= tolerance) && isWithinBounds;
        }


        public void DrawHandles(Graphics g)
        {
            var LTrect = new Rectangle();
            LTrect = new Rectangle((int)LeftTopPoint.X - (7 + 3), (int)LeftTopPoint.Y - (7 + 3), 15, 15);
            Handles.Clear();
            Handles.Add(new Handle(LTrect, new SolidBrush(Color.Green), g, Anchor.LeftTop));
            Handles.ToList().ForEach(n => n.Draw());
        }

        public void DrawRectangleAroundLine(Graphics g)
        {
            RectangleF rect = new RectangleF(leftTopPoint.X, leftTopPoint.Y, Width, Height);
            using (Pen rectPen = new Pen(Color.Green, 1.5f))
            {
                rectPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawRectangle(rectPen, rect);
            }
        }

        public IGraphic Move(PointF p)
        {
            if (Mode.Move == this.Mode)
            {
                leftTopPoint = new PointF((int)leftTopPoint.X + Offset.X, (int)leftTopPoint.Y + Offset.Y);
                rightTopPoint = new PointF((int)leftTopPoint.X + Width + Offset.X, (int)leftTopPoint.Y + Offset.Y);
                rightBottomPoint = new PointF((int)leftTopPoint.X + Width + Offset.X, (int)leftTopPoint.Y + Height + Offset.Y);
                leftBottomPoint = new PointF((int)leftTopPoint.X + Offset.X, (int)leftTopPoint.Y + Height + Offset.Y);
            }
            return this;
        }

        public IRectangle Rotate(PointF p)
        {
            if (Mode == Mode.Rotate)
            {
                double deltaX = p.X - LeftTopPoint.X;
                double deltaY = p.Y - LeftTopPoint.Y;
                // Calculate the angle in radians using Atan2
                float angleRadians = (float)Math.Atan2(deltaY, deltaX);
                // Convert the angle to degrees
                float angleDegrees = angleRadians * (180.0f / (float)Math.PI);
                // Adjust the RotateDegree based on the angle
                RotateDegree = (angleDegrees + 360f) % 360f;
            }
            return this;
        }

        public IGraphic Scale(PointF p)
        {

            return this;
        }

        public bool IsDoubleClickOn(PointF point)
        {
            Mode = Mode.None;
            FontSize = 48.0f;
            TextChangeEventHandler?.Invoke(this, point);
            return true;
        }

        public IGraphic GetInstance(PointF point) => new cText(point)
        {
            PreviusPoint = point,
            IsSelected = true,
        };

        public IGraphic BindEvent(EventHandler<PointF> handler)
        {
            this.TextChangeEventHandler += handler;
            return this;
        }

        public void UpdateSize()
        {
            var _width = ((Text?.Length ?? 0) * 12f) * (FontSize / 16.0f);
            var _height = 24 * (FontSize / 16.0f);
            RightTopPoint = new PointF(LeftTopPoint.X + _width , LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + ((Text?.Length ?? 0) * 12f) * (FontSize / 16.0f), LeftTopPoint.Y + _height);
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + _height);
        }

    }

    public static class PointExtension
    {
        public static Point PointWithRotate(this IRectangle rectangle, Point point, int width, int height)
        {
            double angleInRadians = rectangle.RotateDegree * (Math.PI / 180);
            double cosTheta = Math.Cos(angleInRadians);
            double sinTheta = Math.Sin(angleInRadians);

            int xPrime = (int)(cosTheta * point.X - sinTheta * point.Y);
            int yPrime = (int)(sinTheta * point.X + cosTheta * point.Y);
            Debug.WriteLine(xPrime); Debug.WriteLine(yPrime);
            if (rectangle.RotateDegree == 0)
            {
                return new Point(xPrime, yPrime);
            }
            else if (rectangle.RotateDegree == 180)
            {
                return new Point(Math.Abs(xPrime) + width * 0, Math.Abs(yPrime) + height * 0);
            }
            else
            {
                return new Point(xPrime + width * 0, yPrime + height * 0);

            }
        }

        public static PointF RotatePoint(this PointF point, PointF center, float angleInDegrees)
        {
            // Convert the angle to radians
            float angleInRadians = angleInDegrees * (float)Math.PI / 180f;

            // Translate point to origin
            float translatedX = point.X - center.X;
            float translatedY = point.Y - center.Y;

            // Apply rotation
            float rotatedX = translatedX * (float)Math.Cos(angleInRadians) - translatedY * (float)Math.Sin(angleInRadians);
            float rotatedY = translatedX * (float)Math.Sin(angleInRadians) + translatedY * (float)Math.Cos(angleInRadians);

            // Translate point back
            float finalX = rotatedX + center.X;
            float finalY = rotatedY + center.Y;

            return new PointF(finalX, finalY);
        }

        public static PointF RotatePoint(this Point point, PointF center, float angleInDegrees)
        {
            // Convert the angle to radians
            float angleInRadians = angleInDegrees * (float)Math.PI / 180f;

            // Translate point to origin
            float translatedX = point.X - center.X;
            float translatedY = point.Y - center.Y;

            // Apply rotation
            float rotatedX = translatedX * (float)Math.Cos(angleInRadians) - translatedY * (float)Math.Sin(angleInRadians);
            float rotatedY = translatedX * (float)Math.Sin(angleInRadians) + translatedY * (float)Math.Cos(angleInRadians);

            // Translate point back
            float finalX = rotatedX + center.X;
            float finalY = rotatedY + center.Y;

            return new PointF(finalX, finalY);
        }


        public static bool IsEntered(this RectangleF rect, PointF center, float angleInDegrees, PointF point)
        {
            // Convert the angle to radians
            float angleInRadians = angleInDegrees * (float)Math.PI / 180f;

            Debug.WriteLine($"Handle Point");
            Debug.WriteLine($"{point}, {rect.Location}");

            // Translate point to origin
            float cx = (rect.Location.X + (rect.Location.X + rect.Width)) / 2;
            float cy = (rect.Location.Y + (rect.Location.Y + rect.Height)) / 2;
            float translatedX = cx - center.X;
            float translatedY = cy - center.Y;

            // Apply rotation
            float rotatedX = translatedX * (float)Math.Cos(angleInRadians) - translatedY * (float)Math.Sin(angleInRadians);
            float rotatedY = translatedX * (float)Math.Sin(angleInRadians) + translatedY * (float)Math.Cos(angleInRadians);
            // Translate point back
            float finalX = rotatedX + center.X;
            float finalY = rotatedY + center.Y;
            int _senstivity = 5;
            return (finalX - _senstivity <= point.X && (finalX + rect.Width + _senstivity) >= point.X) && (finalY - _senstivity <= point.Y && (finalY + rect.Height + _senstivity) >= point.Y);
        }


        public static PointF Center(this PointF point, float width, float height)
        {
            PointF center = new PointF(
            point.X + width / 2,
                point.Y + height / 2);
            return center;
        }
        public static PointF Center(this Point point, int width, int height)
        {
            PointF center = new PointF(
            point.X + width / 2,
                point.Y + height / 2);
            return center;
        }

    }

}
