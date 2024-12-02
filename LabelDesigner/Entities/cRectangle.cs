using System.Drawing.Drawing2D;

namespace LabelDesigner.Entities
{
    public class cRectangle : 
        IRectangle,
        IGraphic,
        IRotate,
        IHandles
    {
        private bool isSelected;
        private PointF startPoint;
        private PointF previusPoint;
        private PointF leftBottomPoint;
        private PointF rightTopPoint;
        private PointF rightBottomPoint;
        private PointF leftTopPoint;

        public event EventHandler? ItemSelected;
        public event EventHandler<CursorChangeRequestedArgs>? CursorChangeRequested;
        public event EventHandler ItemDeselected;

        public float Width { get => RightTopPoint.X - LeftTopPoint.X; set { } }
        public float Height { get => RightBottomPoint.Y - RightTopPoint.Y ; set { } }
        public bool IsSelected { get => isSelected; set => isSelected = value; }
        public PointF PreviusPoint { get => previusPoint; set => previusPoint = value; }
        public PointF Offset { get; set; }
        public Anchor Anchor { get; set; }
        public Mode Mode { get; set; }
        public IList<Handle> Handles { get; set; } = new List<Handle>();
        public float RotateDegree { get ; set ; }
        public bool UnderGrouping { get; set; }
        public PointF LeftBottomPoint
        {
            get => leftBottomPoint;
            set => leftBottomPoint = value;
        }

        public PointF RightTopPoint
        {
            get => rightTopPoint;
            set => rightTopPoint = value;
        }

        public PointF RightBottomPoint
        {
            get => rightBottomPoint;
            set => rightBottomPoint = value;
        }

        public PointF LeftTopPoint
        {
            get => leftTopPoint;
            set 
            { 
                leftTopPoint = value;
                
            }
        }
        public SelectMode SelectMode { get; set; }
        public PointF Center => PointF.Empty;

        public RectangleF Boundry
        {
            get
            {
                RectangleF _rect;
                var _x = Math.Min(LeftTopPoint.X, RightBottomPoint.X);
                var _y = Math.Min(LeftTopPoint.Y, RightBottomPoint.Y);
                var _width = Math.Abs(LeftTopPoint.X - RightBottomPoint.X);
                var _height = Math.Abs(LeftTopPoint.Y - RightBottomPoint.Y);
                _rect = new RectangleF(_x, _y, _width, _height);
                return _rect;
            }
        }

        public DrawingMode DrawingMode { get; set; } = DrawingMode.Solid;
        private int _x = 0;
        private int _y = 0;
        public int X { get => (int)LeftTopPoint.X; set => _x = value; }
        public int Y { get => (int)LeftTopPoint.Y; set => _y = value; }
        public PointF OffsetWithRotate { get; set; }

        public cRectangle()
        {
            startPoint = new PointF(0, 0);
        }

        public cRectangle(PointF startPoint)
        {
            LeftTopPoint = startPoint;
            RightTopPoint = new PointF(LeftTopPoint.X + 50, LeftTopPoint.Y);
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + 50);
            RightBottomPoint = new PointF(LeftTopPoint.X + 50, LeftTopPoint.Y + 50);
        }

        public bool Contains(PointF p)
        {
            IsSelected = IsNearPoint(p);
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
                CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor, Mode));
            }
            if (!IsSelected) { CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor.None, Mode.None)); }
            return IsSelected;
        }

        private bool IsNearPoint(PointF p)
        {
            const int NearDistance = 5;
            const int BoundaryMargin = 3;

            float left = LeftTopPoint.X;
            float right = LeftTopPoint.X + Width;
            float top = LeftTopPoint.Y;
            float bottom = LeftTopPoint.Y + Height;

            bool isNearEdge =
                Math.Abs(left - p.X) <= NearDistance ||
                Math.Abs(right - p.X) <= NearDistance ||
                Math.Abs(top - p.Y) <= NearDistance ||
                Math.Abs(bottom - p.Y) <= NearDistance;

            bool isWithinBounds =
                left - BoundaryMargin <= p.X && p.X <= right + BoundaryMargin &&
                top - BoundaryMargin <= p.Y && p.Y <= bottom + BoundaryMargin;

            return isNearEdge && isWithinBounds;
        }

        public IGraphic Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Pen pen = new Pen(Color.Red , 2f))
            {
                g.DrawRectangle( pen ,LeftTopPoint.X , LeftTopPoint.Y ,Width ,Height);
                if (IsSelected)
                {
                    DrawRectangleAroundLine(g);
                    DrawHandles(g);
                }
            }
            return this;
        }

        public void DrawHandles(Graphics g)
        {
            var RTrect = new RectangleF();
            var RBrect = new RectangleF();
            var LTrect = new RectangleF();
            var LBTrect = new RectangleF();

            LTrect = new RectangleF(LeftTopPoint.X - 7, LeftTopPoint.Y - 7, 15, 15);
            LBTrect = new RectangleF(LeftTopPoint.X - 7, (LeftTopPoint.Y + Height)  - 7, 15, 15);
            RTrect = new RectangleF((LeftTopPoint.X + Width) - 7, LeftTopPoint.Y - 7, 15, 15);
            RBrect = new RectangleF((LeftTopPoint.X + Width) - 7, (LeftTopPoint.Y + Height) - 7, 15, 15);

            Handles.Clear();
            Handles.Add(new Handle(RTrect, new SolidBrush(Color.Green), g, Anchor.RightTop));
            Handles.Add(new Handle(RBrect, new SolidBrush(Color.Green), g, Anchor.RightBottom));
            Handles.Add(new Handle(LTrect, new SolidBrush(Color.Green), g, Anchor.LeftTop));
            Handles.Add(new Handle(LBTrect, new SolidBrush(Color.Green), g, Anchor.LeftBottom));
            Handles.ToList().ForEach(n => n.Draw());
        }


        public IGraphic Move(PointF p)
        {
            if (Mode == Mode.Move)
            {
                LeftTopPoint = new PointF(LeftTopPoint.X + Offset.X, LeftTopPoint.Y + Offset.Y);
                LeftBottomPoint = new PointF(LeftBottomPoint.X + Offset.X, LeftBottomPoint.Y + Offset.Y);
                RightTopPoint = new PointF(RightTopPoint.X + Offset.X, RightTopPoint.Y + Offset.Y);
                RightBottomPoint = new PointF(RightBottomPoint.X + Offset.X, RightBottomPoint.Y + Offset.Y);
            }
            else if (Mode == Mode.Resize)
            {
                Scale(p);
            }
            return this;
        }

        public IRectangle Rotate(PointF p)
        {
            return this;
        }

        public IGraphic Scale(PointF p)
        {
            if (Mode == Mode.Resize)
            {
                switch (Anchor)
                {
                    case Anchor.None:
                        break;
                    case Anchor.Right:
                        startPoint.X = leftTopPoint.X + Offset.X;
                        startPoint.Y = leftTopPoint.Y + Offset.Y;
                        break;
                    case Anchor.MidRight:
                        break;
                    case Anchor.Bottom:
                        break;
                    case Anchor.MidBottom:
                        break;
                    case Anchor.Left:
                        break;
                    case Anchor.MidLeft:
                        break;
                    case Anchor.Top:
                        break;
                    case Anchor.MidTop:
                        break;
                    case Anchor.RightTop:
                        RightTopPoint = new PointF(RightTopPoint.X + Offset.X, RightTopPoint.Y);
                        RightBottomPoint = new PointF(RightBottomPoint.X + Offset.X, RightBottomPoint.Y);
                        if (Width < 20)
                        {
                            RightBottomPoint = new PointF(LeftBottomPoint.X + 20, RightBottomPoint.Y);
                            RightTopPoint = new PointF(LeftTopPoint.X + 20, RightTopPoint.Y);
                        }
                        break;
                    case Anchor.LeftTop:
                        break;
                    case Anchor.RightBottom:
                        RightTopPoint = new PointF(RightTopPoint.X + Offset.X, RightTopPoint.Y);
                        RightBottomPoint = new PointF(RightBottomPoint.X + Offset.X, RightBottomPoint.Y + Offset.Y);
                        if (Width < 20)
                        {
                            RightBottomPoint = new PointF(LeftBottomPoint.X + 20, RightBottomPoint.Y);
                            RightTopPoint = new PointF(LeftTopPoint.X + 20, RightTopPoint.Y);
                        }
                        if (Height < 20)
                        {
                            RightBottomPoint = new PointF(RightBottomPoint.X, LeftBottomPoint.Y + 20);
                            RightTopPoint = new PointF(RightTopPoint.X , LeftTopPoint.Y + 20);
                        }
                        break;
                    case Anchor.LeftBottom:
                        break;
                    default:
                        break;
                }
            }
            return this;
        }

        public void DrawRectangleAroundLine(Graphics g)
        {

        }

        public IGraphic GetInstance(PointF point) => new cRectangle(startPoint: point) 
                                                    {PreviusPoint = point,
                                                     IsSelected = true,
                                                     Mode = Mode.Resize,
                                                     Anchor = Entities.Anchor.RightBottom};
    }
}
