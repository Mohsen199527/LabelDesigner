using System.Drawing.Drawing2D;

namespace LabelDesigner.Entities
{
    public class cLine : 
        IGraphic, 
        IHandles
    {
        private PointF startPoint;
        private PointF endPoint;
        private PointF previusPoint;
        private bool isSelected;

        public event EventHandler? ItemSelected;
        public event EventHandler<CursorChangeRequestedArgs>? CursorChangeRequested;
        public event EventHandler ItemDeselected;

        public PointF StartPoint { get => startPoint; set => startPoint = value; }
        public PointF EndPoint { get => endPoint; set => endPoint = value; }
        public PointF PreviusPoint { get => previusPoint; set => previusPoint = value; }
        public bool IsSelected { get => isSelected; set => isSelected = value; }
        public PointF Offset { get; set; }
        public Anchor Anchor { get; set; }
        public Mode Mode { get; set; }
        public IList<Handle> Handles { get; set; } = new List<Handle>();

        public PointF Center => PointF.Empty;

        public bool UnderGrouping { get; set; }

        public RectangleF Boundry
        {
            get
            {
                RectangleF _rect;
                var _x = Math.Min(StartPoint.X, EndPoint.X);
                var _y = Math.Min(StartPoint.Y, EndPoint.Y);
                var _width = Math.Abs(StartPoint.X - EndPoint.X);
                var _height = Math.Abs(StartPoint.Y - EndPoint.Y);
                _rect = new RectangleF(_x, _y, _width, _height);
                return _rect;
            }
        }
        public SelectMode SelectMode { get; set; }
        public DrawingMode DrawingMode { get; set; } = DrawingMode.Fill;
        private int _x = 0;
        private int _y = 0;
        public int X { get => (int)StartPoint.X; set => _x = value; }
        public int Y { get => (int)StartPoint.Y; set => _y = value; }
        public PointF OffsetWithRotate { get; set; }

        public cLine()
        {
            StartPoint = new PointF(0, 0);
            EndPoint = new PointF(100, 100);
        }

        public cLine(PointF startPoint)
        {
            StartPoint = startPoint;
            EndPoint = new PointF(startPoint.X + 50,startPoint.Y + 50);
            PreviusPoint = startPoint;
            IsSelected = true;
            Mode = Mode.Resize;
            Anchor = Entities.Anchor.RightBottom;
        }
        public cLine(PointF startPoint , PointF endPoint)
        {
            StartPoint = startPoint;
            EndPoint = endPoint;
        }

        public bool Contains(PointF p)
        {
            IsSelected = IsPointNearLine(p, startPoint, endPoint);
            if (Handles is not null)
            {
                if (Handles.LastOrDefault(n => n.Rect.Contains(p)) is Handle hndl)
                {
                    this.Mode = Mode.Resize;
                    Anchor = hndl.Anchor;
                }
                else
                {
                    this.Mode = Mode.Move;
                    Anchor = Anchor.None;
                }
                CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor , Mode));
            }
            if (!IsSelected) { CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor.None, Mode.None)); }
            return isSelected;
        }

        public IGraphic Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (Pen pen = new Pen(Color.Red , 2f))
            {
                g.DrawLine(pen, startPoint, endPoint);
                if (IsSelected)
                {
                    DrawRectangleAroundLine(g);
                    DrawHandles(g);
                }               
            }
            return this;
        }

        public IGraphic Move(PointF p)
        {
            if (Mode == Mode.Move)
            {
                startPoint = new PointF(startPoint.X + Offset.X, startPoint.Y + Offset.Y);
                endPoint = new PointF(endPoint.X + Offset.X, endPoint.Y + Offset.Y);
            }
            else if (Mode == Mode.Resize)
            {
                Scale(p);
            }
            return this;
        }

        private bool IsPointNearLine(PointF p, PointF p1, PointF p2)
        {
            const double tolerance = 5;
            double distance = Math.Abs((p2.Y - p1.Y) * p.X - (p2.X - p1.X) * p.Y + p2.X * p1.Y - p2.Y * p1.X) /
                              Math.Sqrt(Math.Pow(p2.Y - p1.Y, 2) + Math.Pow(p2.X - p1.X, 2));
            var isWithinBounds =
                ((p1.Y - 3 <= p.Y && p2.Y + 3 >= p.Y) || (p1.Y + 3 >= p.Y && p2.Y - 3 <= p.Y)) && ((p1.X - 3 <= p.X && p2.X + 3 >= p.X) || (p1.X + 3 >= p.X && p2.X - 3 <= p.X));
            return (distance <= tolerance) && isWithinBounds ;
        }

        public void DrawRectangleAroundLine(Graphics g)
        {
            float minX = Math.Min(startPoint.X, endPoint.X);
            float minY = Math.Min(startPoint.Y, endPoint.Y);
            float maxX = Math.Max(startPoint.X, endPoint.X);
            float maxY = Math.Max(startPoint.Y, endPoint.Y);

            const int padding = 0;
            RectangleF rect = new RectangleF(minX - padding, minY - padding, (maxX - minX) + 2 * padding, (maxY - minY) + 2 * padding);

            using (Pen rectPen = new Pen(Color.Green, 1.5f))
            {
                rectPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            }
        }

        public IGraphic Rotate(PointF p)
        {
            if(Mode == Mode.Rotate)
            {
                //Rotate logic (if needed)
            }
            return this;
        }

        public IGraphic Scale(PointF p)
        {
            if (Mode == Mode.Resize)
            {
                if (Anchor == Anchor.Right)
                {
                    endPoint.X = endPoint.X + Offset.X;
                    endPoint.Y = endPoint.Y + Offset.Y;
                }
                else
                {
                    startPoint.X = startPoint.X + Offset.X;
                    startPoint.Y = startPoint.Y + Offset.Y;
                }
            }
            return this;
        }

        public void DrawHandles(Graphics g)
        {

            var Rrect = new RectangleF();
            var Lrect = new RectangleF();
            //var Trect = new Rectangle();

            Rrect = new RectangleF(startPoint.X - 7, startPoint.Y - 7, 15, 15);
            Lrect = new RectangleF(endPoint.X - 7, endPoint.Y - 7, 15, 15);

            Handles.Clear();
            Handles.Add(new Handle(Lrect, new SolidBrush(Color.Green), g, Anchor.Right));
            Handles.Add(new Handle(Rrect, new SolidBrush(Color.Green), g, Anchor.Left));
            Handles.ToList().ForEach(n => n.Draw());
        }

        public IGraphic GetInstance(PointF point) => new cLine(startPoint: point)
                                                    {PreviusPoint = point,
                                                     IsSelected = true,
                                                     Mode = Mode.Resize,
                                                     Anchor = Entities.Anchor.Right};
    }
}
