using LabelDesigner.UI_Models;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
namespace LabelDesigner.Entities
{
    public class cText : 
        IGraphic,
        IHandles,
        IText,
        IRectangle,
        IRotate,
        INotifyPropertyChanged
    {


        public event EventHandler ItemSelected;
        public event EventHandler<CursorChangeRequestedArgs> CursorChangeRequested;
        public event EventHandler ItemDeselected;
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<PointF>? TextChangeEventHandler;

        private string? text = "Tahoma";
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
        private float fontSize = 18;
        private bool bold;
        private bool italic;
        private bool underLine;
        public float Width { get => width; set => width = value; }
        public float Height { get => height; set => height = value; }
        public bool IsSelected { get => isSelected; set => isSelected = value; }
        public bool UnderGrouping { get; set; }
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
        public PointF LeftTopPoint 
        { 
            get => leftTopPoint; 
            set 
            { 
                leftTopPoint = value;
                OnPropertyChanged(); 
                OnPropertyChanged(nameof(X));
                OnPropertyChanged(nameof(Y));
            } 
        }
        public PointF LeftBottomPoint { get => leftBottomPoint; set => leftBottomPoint = value; }
        public PointF RightTopPoint { get => rightTopPoint; set => rightTopPoint = value; }
        public PointF RightBottomPoint { get => rightBottomPoint; set => rightBottomPoint = value; }
        public PointF Center => new PointF(
                                            LeftTopPoint.X + Width / 2,
                                            LeftTopPoint.Y + Height / 2);

        public bool IsSingleLine => LineMode == LineModes.SingleLine;

        public LineModes LineMode { get; set; }
        public float FontSize 
        { 
            get => fontSize;
            set
            {
                if (fontSize != value)
                {
                    fontSize = value;
                    OnPropertyChanged();
                }
            }
        } 
        private string _fontFamily = "Tahoma";
        public string FontFamily 
        { 
          get => _fontFamily; 
          set 
            { 
                _fontFamily = value;
                OnPropertyChanged(); 
            } 
        }
        public bool Bold 
        {
            get => bold;
            set
            {
                if (bold != value)
                {
                    bold = value;
                    Debug.WriteLine($"Font Bold into cText: {bold}");
                    OnPropertyChanged();
                }
            }
        }
        public bool UnderLine 
        {
            get => underLine;
            set
            {
                if (underLine != value)
                {
                    underLine = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool Italic 
        {
            get => italic;
            set
            {
                if (italic != value)
                {
                    italic = value;
                    OnPropertyChanged();
                }
            }
        }
        private Color _color = Color.Red;
        public Color Color 
        { 
            get => _color;
            set
            {
                _color = value;
                OnPropertyChanged();
            }
        }
        public StringAlignment StringAlignment { get; set; } = SelectedTextSettings.StringAlignment;
        public SelectMode SelectMode { get; set; }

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

        public DrawingMode DrawingMode { get; set; } = DrawingMode.Fill;
        public int X 
        { 
            get => (int)LeftTopPoint.X; 
            set 
            {   
                OffsetPointsX(value); 
                OnPropertyChanged(); 
            } 
        }
        public int Y 
        { 
            get => (int)LeftTopPoint.Y;
            set 
            { 
                OffsetPointsY(value); 
                OnPropertyChanged(); 
            } 
        }

        public PointF OffsetWithRotate { get; set; }

        public void OffsetPointsX(int valueOffset)
        {
            float _valX_offset = valueOffset - LeftTopPoint.X;
            LeftTopPoint = new PointF(leftTopPoint.X + _valX_offset, leftTopPoint.Y);
            RightTopPoint = new PointF(rightTopPoint.X + _valX_offset , rightTopPoint.Y); 
            RightBottomPoint = new PointF(rightBottomPoint.X + _valX_offset, rightBottomPoint.Y);
            LeftBottomPoint = new PointF(leftBottomPoint.X + _valX_offset, leftBottomPoint.Y);
        }
        public void OffsetPointsY(int valueOffset)
        {
            float _valY_offset = valueOffset - LeftTopPoint.Y;
            LeftTopPoint = new PointF(leftTopPoint.X , leftTopPoint.Y + _valY_offset);
            RightTopPoint = new PointF(rightTopPoint.X , rightTopPoint.Y + _valY_offset);
            RightBottomPoint = new PointF(rightBottomPoint.X , rightBottomPoint.Y + _valY_offset);
            LeftBottomPoint = new PointF(leftBottomPoint.X , leftBottomPoint.Y + _valY_offset);
        }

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
                    CursorChangeRequested?.Invoke(this,new CursorChangeRequestedArgs(Anchor,Mode));                  
                }
                else
                {
                    this.Mode = Mode.Move;
                    Anchor = Anchor.None;
                    CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor, Mode));
                }
            }
            if (IsSelected) 
            { 
                ItemSelected?.Invoke(this, EventArgs.Empty); 
            } 
            else 
            { 
                ItemDeselected?.Invoke(this, EventArgs.Empty);
                CursorChangeRequested?.Invoke(this, new CursorChangeRequestedArgs(Anchor.None, Mode.None));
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

            using (Brush brush = new SolidBrush(Color))
            {
                RectangleF _rect = new RectangleF(LeftTopPoint, new SizeF(Width, Height));
                PointF center = LeftTopPoint;
                var _state = g.Save();
                g.TranslateTransform(LeftTopPoint.X, LeftTopPoint.Y);
                g.RotateTransform(RotateDegree);
                g.TranslateTransform(-LeftTopPoint.X, -LeftTopPoint.Y);
                SizeF _size = g.MeasureString(Text, new Font(familyName: FontFamily, emSize: FontSize, style: _fontStyle()));
                Width = (float)(_size.Width + 100); Height = _size.Height;
                if(_size.Width + 100 != Width)
                {
                    IncreaseSize(_size);
                }
                ////Width =(float)(_size.Width + 100 ) ; Height = _size.Height;
                //RightTopPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y);
                //RightBottomPoint = new PointF(LeftTopPoint.X + ((Text?.Length ?? 0) * 12f) * (FontSize / 16.0f), LeftTopPoint.Y + Height);
                //LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + Height);
                ////IncreaseSize(_size);
                // make center for draw string move according to string alignment value               

                g.DrawString(Text, new Font(familyName:FontFamily,emSize: FontSize, style: _fontStyle()), brush,
                new PointF(Centralize(_size), LeftTopPoint.Y), format: new() { 
                    Alignment = this.StringAlignment ,
                    FormatFlags = StringAlignment == StringAlignment.Near ? StringFormatFlags.DirectionRightToLeft : 0
                });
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

        private void IncreaseSize(SizeF size)
        {
            if(StringAlignment == StringAlignment.Far)
            {
                if(this.Mode == Mode.None)
                {
                    RightTopPoint = new PointF(LeftTopPoint.X + Width, LeftTopPoint.Y);
                    RightBottomPoint = new PointF(LeftTopPoint.X + ((Text?.Length ?? 0) * 12f) * (FontSize / 16.0f), LeftTopPoint.Y + Height);
                    LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + Height);
                }
            }
            else 
            {
                if (this.Mode == Mode.None)
                {
                    LeftTopPoint = new PointF(RightTopPoint.X - (Width + 100), RightTopPoint.Y);
                    RightBottomPoint = new PointF(RightTopPoint.X, RightTopPoint.Y + Height);
                    LeftBottomPoint = new PointF(RightTopPoint.X - (Width + 100), RightTopPoint.Y + Height);
                }
            }

        }

        private float Centralize(SizeF sizeF )
        {
            switch (StringAlignment)
            {
                case StringAlignment.Center:
                    return (LeftTopPoint.X + Width / 2);
                case StringAlignment.Near:
                    return (LeftTopPoint.X + Width);                   
                case StringAlignment.Far:
                    return LeftTopPoint.X + sizeF.Width;
                default:
                    return LeftTopPoint.X;
            }
        }

        private FontStyle _fontStyle() => (Bold ? FontStyle.Bold : FontStyle.Regular) |
                                          (UnderLine ? FontStyle.Underline : FontStyle.Regular) |
                                          (Italic ? FontStyle.Italic : FontStyle.Regular);




        private bool IsNear(PointF p, PointF p1, PointF p2)
        {
            const double tolerance = 3;
            double distance = Math.Abs((p2.Y - p1.Y) * p.X - (p2.X - p1.X) * p.Y + p2.X * p1.Y - p2.Y * p1.X) /
                              Math.Sqrt(Math.Pow(p2.Y - p1.Y, 2) + Math.Pow(p2.X - p1.X, 2));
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
                if (StringAlignment == StringAlignment.Near)
                {
                    LeftTopPoint = new PointF(leftTopPoint.X + Offset.X, leftTopPoint.Y + Offset.Y);
                    RightTopPoint = new PointF(leftTopPoint.X + Width + Offset.X, leftTopPoint.Y + Offset.Y);
                    RightBottomPoint = new PointF(leftTopPoint.X + Width + Offset.X, leftTopPoint.Y + Height + Offset.Y);
                    LeftBottomPoint = new PointF(leftTopPoint.X + Offset.X, leftTopPoint.Y + Height + Offset.Y);
                }
                else
                {
                    RightTopPoint = new PointF(rightTopPoint.X + Offset.X, rightTopPoint.Y + Offset.Y);
                    LeftTopPoint = new PointF(rightTopPoint.X - Width + Offset.X, rightTopPoint.Y + Offset.Y);
                    LeftBottomPoint = new PointF(rightTopPoint.X - Width + Offset.X, rightTopPoint.Y + Height + Offset.Y);
                    RightBottomPoint = new PointF(rightTopPoint.X + Offset.X, rightTopPoint.Y + Height + Offset.Y);

                }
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

        private void OnPropertyChanged([CallerMemberName] string PropName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropName));
        }

  
        public static cText Empty = new cText();

    }

    public static class cTextExtension
    {
        public static cText OffsetPoints(this cText ctext , int offsetValue)
        {
            return ctext;
        }
    }

    public static class PointExtension
    {
        public static Point PointWithRotate(this IRotate _rotate, Point point, int width, int height)
        {
            double angleInRadians = _rotate.RotateDegree * (Math.PI / 180);
            double cosTheta = Math.Cos(angleInRadians);
            double sinTheta = Math.Sin(angleInRadians);

            int xPrime = (int)(cosTheta * point.X - sinTheta * point.Y);
            int yPrime = (int)(sinTheta * point.X + cosTheta * point.Y);
            if (_rotate.RotateDegree == 0)
            {
                return new Point(xPrime, yPrime);
            }
            else if (_rotate.RotateDegree == 180)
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
