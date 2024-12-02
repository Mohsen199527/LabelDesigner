using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.BarCode;
using LabelDesigner.UI_Models;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Imaging;
namespace LabelDesigner.Entities
{
    public class cBarCode :
        INotifyPropertyChanged,
        IBarCode,
        IGraphic,
        IRectangle,
        IRotate,
        IHandles
    {
        private PointF leftTopPoint;
        private PointF rightTopPoint;
        private PointF rightBottomPoint;
        private PointF leftBottomPoint;
        private bool _isSelected;
        private bool _underGrouping;
        private PointF _previusPoint;
        private PointF _offset;
        private PointF _offsetWithRotate;
        private Anchor _anchor;
        private Mode _mode;
        private DrawingMode _drawingMode;
        private SelectMode _selectMode;
        private int _x;
        private int _y;
        private string? _barcodeText;
        private Symbol _symbolog = SelectedBarcodeSettings.Symbol;
        private float _barcodeTextYSpace;
        private float _fontSize = 18f;
        private string? _fontFamily = "Tahoma";
        private bool _bold;
        private bool _underline;
        private bool _italic;
        private Color _color = Color.Black;
        private float rotateDegree;
        private StringAlignment _stringAlignment;
        public IList<Handle> Handles { get; set; } = new List<Handle>();

        public PointF Center => LeftTopPoint;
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
    public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public bool UnderGrouping
        {
            get => _underGrouping;
            set
            {
                if (_underGrouping != value)
                {
                    _underGrouping = value;
                    OnPropertyChanged(nameof(UnderGrouping));
                }
            }
        }

        public PointF PreviusPoint
        {
            get => _previusPoint;
            set
            {
                if (_previusPoint != value)
                {
                    _previusPoint = value;
                    OnPropertyChanged(nameof(PreviusPoint));
                }
            }
        }

        public PointF Offset
        {
            get => _offset;
            set
            {
                if (_offset != value)
                {
                    _offset = value;
                    OnPropertyChanged(nameof(Offset));
                }
            }
        }

        public Anchor Anchor
        {
            get => _anchor;
            set
            {
                if (_anchor != value)
                {
                    _anchor = value;
                    OnPropertyChanged(nameof(Anchor));
                }
            }
        }

        public Mode Mode
        {
            get => _mode;
            set
            {
                if (_mode != value)
                {
                    _mode = value;
                    OnPropertyChanged(nameof(Mode));
                }
            }
        }

        public DrawingMode DrawingMode
        {
            get => _drawingMode;
            set
            {
                if (_drawingMode != value)
                {
                    _drawingMode = value;
                    OnPropertyChanged(nameof(DrawingMode));
                }
            }
        }

        public PointF LeftTopPoint
        {
            get => leftTopPoint;
            set
            {
                leftTopPoint = value;
                OnPropertyChanged(nameof(LeftTopPoint));
                OnPropertyChanged(nameof(X));
                OnPropertyChanged(nameof(Y));
            }
        }
        public PointF LeftBottomPoint { get => leftBottomPoint; set => leftBottomPoint = value; }
        public PointF RightTopPoint { get => rightTopPoint; set => rightTopPoint = value; }
        public PointF RightBottomPoint { get => rightBottomPoint; set => rightBottomPoint = value; }
        private float TextHeight { get; set; }

        public SelectMode SelectMode
        {
            get => _selectMode;
            set
            {
                if (_selectMode != value)
                {
                    _selectMode = value;
                    OnPropertyChanged(nameof(SelectMode));
                }
            }
        }

        public int X
        {
            get => _x;
            set
            {
                if (_x != value)
                {
                    _x = value;
                    OnPropertyChanged(nameof(X));
                }
            }
        }

        public int Y
        {
            get => _y;
            set
            {
                if (_y != value)
                {
                    _y = value;
                    OnPropertyChanged(nameof(Y));
                }
            }
        }

        public Symbol Symbolog
        {
            get  {
                return _symbolog; }
            set
            {
                if (_symbolog != value)
                {
                    _symbolog = value;
                    BarCodeImage = BarCodeGenerator.GetImage(symbol: Symbolog, Text: Text, ModelSize: ModelSize);
                    OnPropertyChanged(nameof(Symbolog));
                }
            }
        }

        public float BarcodeTextYSpace
        {
            get => _barcodeTextYSpace;
            set
            {
                if (_barcodeTextYSpace != value)
                {
                    _barcodeTextYSpace = value;
                    OnPropertyChanged(nameof(BarcodeTextYSpace));
                }
            }
        }

        public float FontSize
        {
            get => _fontSize;
            set
            {
                if (_fontSize != value)
                {
                    _fontSize = value;
                    OnPropertyChanged(nameof(FontSize));
                }
            }
        }

        public string? FontFamily
        {
            get => _fontFamily;
            set
            {
                if (_fontFamily != value)
                {
                    _fontFamily = value;
                    OnPropertyChanged(nameof(FontFamily));
                }
            }
        }

        public bool Bold
        {
            get => _bold;
            set
            {
                if (_bold != value)
                {
                    _bold = value;
                    OnPropertyChanged(nameof(Bold));
                }
            }
        }

        public bool UnderLine
        {
            get => _underline;
            set
            {
                if (_underline != value)
                {
                    _underline = value;
                    OnPropertyChanged(nameof(UnderLine));
                }
            }
        }

        public bool Italic
        {
            get => _italic;
            set
            {
                if (_italic != value)
                {
                    _italic = value;
                    OnPropertyChanged(nameof(Italic));
                }
            }
        }

        public Color Color
        {
            get => _color;
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged(nameof(Color));
                }
            }
        }

        private Bitmap? BarCodeImage { get; set; }

        public StringAlignment StringAlignment
        {
            get => _stringAlignment;
            set
            {
                if (_stringAlignment != value)
                {
                    _stringAlignment = value;
                    OnPropertyChanged(nameof(StringAlignment));
                }
            }
        }
        private float width; private float height;
        public float Width { get => RightTopPoint.X - LeftTopPoint.X; set { } }
        public float Height { get => (RightBottomPoint.Y - RightTopPoint.Y) ; set { } }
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
        private string? _text;
        public string? Text 
        { 
            get => _text;
            set 
            {
                if (_text != value)
                {
                    _text = value;
                    BarCodeImage = BarCodeGenerator.GetImage(symbol: Symbolog,Text: value , ModelSize: ModelSize);
                    OnPropertyChanged(nameof(Text));
                }
            }
        }

        public PointF OffsetWithRotate 
        {
            get
            {
                return _offsetWithRotate;
            }
            set
            {
                if (_offsetWithRotate != value)
                {
                    _offsetWithRotate = value;
                    OnPropertyChanged(nameof(OffsetWithRotate));
                }
            }
        }

        private int _modelSize = SelectedBarcodeSettings.ModelSize;
        public int ModelSize
        {
            get => _modelSize;
            set
            {
                if (_modelSize != value)
                {
                    _modelSize = value;
                    BarCodeImage = BarCodeGenerator.GetImage(symbol: Symbolog, Text : Text, ModelSize: ModelSize);
                    OnPropertyChanged(nameof(ModelSize));
                }
            }
        }

        public event EventHandler? ItemSelected;
        public event EventHandler? ItemDeselected;
        public event EventHandler<CursorChangeRequestedArgs>? CursorChangeRequested;
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<PointF>? TextChangeEventHandler;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public bool Contains(PointF p)
        {
            IsSelected = IsNearPoint(p);
            if (Handles is not null)
            {
                if (Handles.LastOrDefault(n => n.Rect.IsEntered(LeftTopPoint, (float)RotateDegree, p)) is Handle hndl)
                {
                    if (hndl.Anchor == Anchor.LeftTop)
                    {
                        Mode = Mode.Rotate;
                    }
                    else
                    {
                        this.Mode = Mode.Resize;
                    }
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
            return IsSelected;
        }

        PointF ltp, rtp, lbp, rbp;
        private bool IsNearPoint(PointF p)
        {
            ltp = LeftTopPoint;
            rtp = rightTopPoint.RotatePoint(leftTopPoint, (float)RotateDegree);
            lbp = new PointF(leftBottomPoint.X , leftBottomPoint.Y + TextHeight).RotatePoint(leftTopPoint, (float)RotateDegree);
            rbp = new PointF(rightBottomPoint.X , rightBottomPoint.Y + TextHeight).RotatePoint(leftTopPoint, (float)RotateDegree);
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

        public IGraphic Draw(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color))
            {
                PointF center = LeftTopPoint;
                var _state = g.Save();
                g.TranslateTransform(LeftTopPoint.X, LeftTopPoint.Y);
                g.RotateTransform(RotateDegree);
                g.TranslateTransform(-LeftTopPoint.X, -LeftTopPoint.Y);
                SizeF _size = g.MeasureString(Text, new Font(FontFamily, FontSize, FontStyle.Bold));
                //Width = _size.Width;
                TextHeight = _size.Height;
                //BarCodeImage = BarCodeGenerator.GetImage(width: (int)Width, height: (int)Height, symbol: Symbolog, Text);
                //UpdateSize();
                if (BarCodeImage is not null)
                {
                    g.DrawImage(BarCodeImage, LeftTopPoint);
                }
                var _rect = new RectangleF(new PointF(LeftBottomPoint.X, LeftBottomPoint.Y),new ( Width ,_size.Height));
                var _format = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center};
                g.DrawString(Text, new Font(FontFamily, FontSize, FontStyle.Bold), brush,
               _rect , format: _format);
                //g.DrawRectangle(new Pen(new SolidBrush(Color.Red), 1), _rect);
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

        public IGraphic GetInstance(PointF point) => new cBarCode(initPoint: point)
        {
            PreviusPoint = point,
            IsSelected = true,
        };

        public IGraphic Move(PointF p)
        {
            if (Mode.Move == this.Mode)
            {
                LeftTopPoint = new PointF(LeftTopPoint.X + Offset.X, LeftTopPoint.Y + Offset.Y);
                LeftBottomPoint = new PointF(LeftBottomPoint.X + Offset.X, LeftBottomPoint.Y + Offset.Y);
                RightTopPoint = new PointF(RightTopPoint.X + Offset.X, RightTopPoint.Y + Offset.Y );
                RightBottomPoint = new PointF(RightBottomPoint.X + Offset.X, RightBottomPoint.Y + Offset.Y );
            }
            else if (Mode == Mode.Resize)
            {
                Scale(p);
            }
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
                        LeftTopPoint= new PointF(leftTopPoint.X + Offset.X , LeftTopPoint.Y);
                        LeftTopPoint = new PointF( LeftTopPoint.X , leftTopPoint.Y + Offset.Y);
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
                        RightTopPoint = new PointF(RightTopPoint.X + OffsetWithRotate.X, RightTopPoint.Y);
                        RightBottomPoint = new PointF(RightBottomPoint.X + OffsetWithRotate.X, RightBottomPoint.Y + OffsetWithRotate.Y);
                        LeftBottomPoint = new PointF(LeftBottomPoint.X, LeftBottomPoint.Y + OffsetWithRotate.Y);
                        if (Width < 20)
                        {
                            RightBottomPoint = new PointF(LeftBottomPoint.X + 20, RightBottomPoint.Y);
                            RightTopPoint = new PointF(LeftTopPoint.X + 20, RightTopPoint.Y);
                            LeftBottomPoint = new PointF(LeftBottomPoint.X , RightBottomPoint.Y);
                        }
                        if (Height < 20)
                        {
                            RightBottomPoint = new PointF(RightBottomPoint.X, LeftTopPoint.Y + 20);
                            RightTopPoint = new PointF(RightTopPoint.X, LeftTopPoint.Y);
                            LeftBottomPoint = new PointF(LeftBottomPoint.X , LeftTopPoint.Y + 20);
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

        public void DrawHandles(Graphics g)
        {
            //var RTrect = new RectangleF();
            var RBrect = new RectangleF();
            var LTrect = new RectangleF();
            //var LBTrect = new RectangleF();

            LTrect = new RectangleF(LeftTopPoint.X - 7, LeftTopPoint.Y - 7, 15, 15);
            //LBTrect = new RectangleF(LeftTopPoint.X - 7, (LeftTopPoint.Y + Height + TextHeight) - 7, 15, 15);
            //RTrect = new RectangleF((LeftTopPoint.X + Width) - 7, LeftTopPoint.Y - 7, 15, 15);
            RBrect = new RectangleF((LeftTopPoint.X + Width) - 7, (LeftTopPoint.Y + Height + TextHeight) - 7, 15, 15);

            Handles.Clear();
            //Handles.Add(new Handle(RTrect, new SolidBrush(Color.Green), g, Anchor.RightTop));
            Handles.Add(new Handle(RBrect, new SolidBrush(Color.Green), g, Anchor.RightBottom));
            Handles.Add(new Handle(LTrect, new SolidBrush(Color.Green), g, Anchor.LeftTop));
            //Handles.Add(new Handle(LBTrect, new SolidBrush(Color.Green), g, Anchor.LeftBottom));
            Handles.ToList().ForEach(n => n.Draw());
        }

        public void DrawRectangleAroundLine(Graphics g)
        {
            RectangleF rect = new RectangleF(leftTopPoint.X, leftTopPoint.Y, Width, Height + TextHeight);
            using (Pen rectPen = new Pen(Color.Green, 1.5f))
            {
                rectPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawRectangle(rectPen, rect);
            }
        }

        public cBarCode(PointF initPoint)
        {
            LeftTopPoint = initPoint;
            RightTopPoint = new PointF(LeftTopPoint.X + 300f, LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + 300f, LeftTopPoint.Y + 50f );
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + 50f );
            this.Text = $"234123456789";
        }

        public cBarCode()
        {
            LeftTopPoint = new PointF(0,0);
            RightTopPoint = new PointF(LeftTopPoint.X + 20f, LeftTopPoint.Y);
            RightBottomPoint = new PointF(LeftTopPoint.X + 20f, LeftTopPoint.Y + 10f );
            LeftBottomPoint = new PointF(LeftTopPoint.X, LeftTopPoint.Y + 10f );
            this.Text = $"234";
        }

        public bool IsDoubleClickOn(PointF point)
        {
            Mode = Mode.None;
            TextChangeEventHandler?.Invoke(this, point);
            return true;
        }

        public static cBarCode Empty = new cBarCode();

    }

    public class BarCodeGenerator 
    {
        public static Bitmap GetImage(int width , int height ,Symbol symbol , string? Text )
        {
            BarCodeControl _brc = new BarCodeControl();
            _brc.Height = height;
            _brc.Width = width;

            _brc.Module = 5;
            _brc.Font = new Font("Tahoma", 12f);
            switch (symbol)
            {
                case Symbol.EAN13:
                    _brc.Symbology = new EAN13Generator();
                    break;
                case Symbol.EAN128:
                _brc.Symbology = new EAN128Generator();
                    break;
                default:
                    break;
            }
            _brc.Text = Text??"";
            _brc.ShowText = false;
            System.Drawing.Bitmap bitmap = new Bitmap(_brc.ExportToImage(ImageFormat.Bmp),new Size(width,height));
            return bitmap;
        }
        private static int _index = 0;
        public static Bitmap GetImage(Symbol symbol, string? Text ,int ModelSize)
        {
            _index++;
            BarCodeControl _brc = new BarCodeControl();
            _brc.BackColor = Color.White;
            _brc.Module = ModelSize;
            _brc.Height = (int)(100*(int)_brc.Module*.4);
            _brc.Width = 250 * (int)_brc.Module;
            switch (symbol)
            {
                case Symbol.EAN13:
                    _brc.Symbology = new EAN13Generator();
                    break;
                case Symbol.EAN128:
                    _brc.Symbology = new EAN128Generator();
                    break;
                default:
                    break;
            }
            _brc.Text = Text;
            _brc.ShowText = false;
            System.Drawing.Bitmap bitmap = new Bitmap(_brc.ExportToImage(ImageFormat.Bmp));
             
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    Color pixelColor = bitmap.GetPixel(x, y);
                    if (bitmap.GetPixel(x, y) != Color.Black)
                    {
                        if (pixelColor.R > 240 && pixelColor.G > 240 && pixelColor.B > 240) // Adjust tolerance as needed
                        {
                            bitmap.SetPixel(x, y, Color.Transparent);
                        }
                    }
                }
            }

            return bitmap;
        }
    }
}
