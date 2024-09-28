using DevExpress.Mvvm.Native;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.X509.Qualified;
using LabelDesigner.Components;
using LabelDesigner.Entities;
using System.Data;
using System.Drawing.Drawing2D;

namespace LabelDesigner
{
    public partial class Main_frm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private float zoomFactor = 1.0f;
        private PointF focusPoint = new PointF(0f, 0f);
        private bool moveBord = false;
        private Point lastMousePosition;
        private bool isDrawable = false;
        private Point _testPoint;
        private List<Entities.IGraphic> GraphicList = new List<Entities.IGraphic>();
        private IGraphic? Graphic;
        private Type graphicType;
        RoundedTextBox? roundedTextBox;
        private bool _downBtnBold = false;
        public Main_frm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            SetDoubleBuffered(Bord);
            InitEvent();
            chkBold.ItemClick += (s, e) =>
            {
                if (chkBold.Checked)
                {
                    //btnBoldTextStyle.ItemAppearance.Normal.BackColor = Color.Yellow;      
                }
                else{
                    //btnBoldTextStyle.ItemAppearance.Normal.BackColor = Color.White;
                }
            };

        }

        private void InitEvent()
        {
            Bord.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                g.ScaleTransform(zoomFactor, zoomFactor);
                g.TranslateTransform(focusPoint.X, focusPoint.Y);

                DrawRect(g);
                GraphicList.ForEach(graph => graph.Draw(e.Graphics));

                if (Bord.Contains(roundedTextBox))
                {
                    var _point = new Point((int)((roundedTextBox!.Location.X + 5 - focusPoint.X * zoomFactor) / zoomFactor), (int)((roundedTextBox!.Location.Y + 5  - focusPoint.Y * zoomFactor) / zoomFactor));

                    Rectangle rect = new Rectangle((int)(_point.X ),(int)(_point.Y ),(int)(roundedTextBox.Size.Width/zoomFactor ), (int)(roundedTextBox.Size.Height/zoomFactor ));
                    GraphicsPath path = GetRoundedRectanglePath(rect, (int)(2/zoomFactor)<=0?1: (int)(2 / zoomFactor));
                    using (Brush brush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
                    {
                        g.FillPath(brush, path);
                    }
                }
            };
            Bord.MouseWheel += (s, e) => 
            {
                float oldZoomFactor = zoomFactor;
                if (e.Delta > 0)
                {
                    zoomFactor *= 1.1f; // Zoom in
                }
                else
                {
                    zoomFactor /= 1.1f; // Zoom out
                }
                focusPoint.X -= (int)(e.X / oldZoomFactor - e.X / zoomFactor);
                focusPoint.Y -= (int)(e.Y / oldZoomFactor - e.Y / zoomFactor);
                Bord.Invalidate();
            };
            Bord.MouseDown += (s, e) =>
            {
                if (roundedTextBox is not null && !(e.Location == roundedTextBox.Location))
                {
                    foreach (RoundedTextBox rtb in Bord.Controls.OfType<RoundedTextBox>())
                    {
                        rtb.Dispose();
                        Bord.Controls.Remove(rtb);
                    }
                    this.Refresh();
                }
                _testPoint = e.Location;
                var _point = new Point((int)((e.Location.X - focusPoint.X * zoomFactor) / zoomFactor), (int)((e.Location.Y - focusPoint.Y * zoomFactor) / zoomFactor));
                var _movable = e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control;
                if (_movable)
                {
                    moveBord = true;
                    lastMousePosition = e.Location;
                    Bord.Cursor = Cursors.SizeAll ;
                }
                else
                {
                    moveBord = false;
                    Bord.Cursor = Cursors.Default;
                }
                if (e.Clicks > 1)
                {
                    foreach (IText itxt in GraphicList.Where(n => n.Contains(_point)).OfType<IText>())
                    {
                        itxt.IsDoubleClickOn(_point);
                        Bord.Invalidate();
                    }
                }
                else
                {
                    if (e.Button == MouseButtons.Left && !_movable && isDrawable)
                    {
                        //GraphicList.Add(Graphic!.GetInstance(_point).BindEvent(IText_TextChanged));
                        GraphicList.Add(((IGraphic)Activator.CreateInstance(graphicType)).GetInstance(new PointF(_point.X , _point.Y)));
                        Graphic = null;
                        Bord.Invalidate();
                    }
                    if (e.Button == MouseButtons.Left && !_movable && !isDrawable)
                    {
                        GraphicList.ForEach(graph =>
                        {
                            if (graph.Contains(_point))
                            {
                                graph.PreviusPoint = _point;
                            }
                        });
                        Bord.Invalidate();
                    }
                }
            };
            Bord.MouseUp += (s, e) =>
            {
                moveBord = false;
                isDrawable = false;
                Bord.Cursor = Cursors.Default;
                GraphicList.ForEach(graph => { graph.Mode = Mode.None; });
                Bord.Invalidate();
            };
            this.KeyDown += (s,e)=> 
            {
                switch (e.KeyCode)
                {
                    case Keys.Left:
                        focusPoint.X -= 10f;
                        break;
                    case Keys.Right:
                        focusPoint.X += 10f; ;
                        break;
                    case Keys.Up:
                        focusPoint.Y -= 10f; ;
                        break;
                    case Keys.Down:
                        focusPoint.Y += 10f; ;
                        break;
                    default:
                        break;
                }
                Bord.Invalidate();
            };
            btnLine.ItemClick += (s, e) =>
            {
                isDrawable = true;
                Graphic = new cLine();
                graphicType = typeof(cLine);
                GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnRectangle.ItemClick += (s, e) =>
            {
                isDrawable = true;
                Graphic = new cRectangle();
                graphicType = typeof(cRectangle);
                GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnText.ItemClick += (s, e) =>
            {
                isDrawable = true;
                Graphic = new cText();
                graphicType = typeof(cText);
                GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnLine.ItemDoubleClick += (s, e) =>
            {
                isDrawable = false;
                var oldZoomFactor = zoomFactor;
                var _point = new Point((int)(Bord.Width / 2f / oldZoomFactor - focusPoint.X), (int)(Bord.Height / 2f / oldZoomFactor - focusPoint.Y));
                GraphicList.Add( new cLine(_point , new Point(_point.X + 100 , _point.Y + 100)) { PreviusPoint = _point, IsSelected = true, Mode = Mode.None });
                Bord.Invalidate();
            };

            btnText.ItemDoubleClick += (s, e) =>
            {
                isDrawable = false;

                var oldZoomFactor = zoomFactor;
                var _point = new Point((int)(Bord.Width / 2f / oldZoomFactor - focusPoint.X), (int)(Bord.Height / 2f / oldZoomFactor - focusPoint.Y));

                var _txt = new cText("TestTestT", _point)
                {
                    PreviusPoint = _point,
                    IsSelected = true,
                    Mode = Mode.None
                };
                _txt.TextChangeEventHandler += (sender, e) =>
                {

                    var _point1 = new Point((int)((e.X + focusPoint.X)*zoomFactor ), (int)((e.Y + focusPoint.Y)*zoomFactor ));

                    roundedTextBox = new RoundedTextBox(_txt, size: new Size(200,50))
                    {
                        Location = new Point(_point1.X , _point1.Y)
                    };

                    roundedTextBox.Invalidate();

                    Bord.Controls.Add(roundedTextBox);
                };

                GraphicList.Add(_txt);

                Bord.Invalidate();
            };

            btnRectangle.ItemDoubleClick += (s, e) =>
            {
                isDrawable = false;
                var oldZoomFactor = zoomFactor;
                var _point = new Point((int)(Bord.Width / 2f / oldZoomFactor - focusPoint.X), (int)(Bord.Height / 2f / oldZoomFactor - focusPoint.Y));
                GraphicList.Add(new cRectangle(_point) { PreviusPoint = _point, IsSelected = true, Mode = Mode.None });
                Bord.Invalidate();
            };
            Bord.MouseMove += (s, e) =>
            {
                lblMouseLocation.Caption = $"X : {e.Location.X / zoomFactor - focusPoint.X} Y : {e.Location.Y / zoomFactor - focusPoint.Y}";
                if (moveBord)
                {
                    var dx = (e.X - lastMousePosition.X) / zoomFactor;
                    var dy = (e.Y - lastMousePosition.Y) / zoomFactor;

                    focusPoint = new PointF(focusPoint.X + dx, focusPoint.Y + dy);

                    lastMousePosition = e.Location;
                    Bord.Invalidate();
                }
                GraphicList.Where(n =>  n.IsSelected == true).ToList().ForEach(graph =>
                {
                    var dx = (e.X - lastMousePosition.X) / zoomFactor;
                    var dy = (e.Y - lastMousePosition.Y) / zoomFactor;
                    var _point = new Point((int)((e.Location.X - focusPoint.X * zoomFactor) / zoomFactor), (int)((e.Location.Y - focusPoint.Y * zoomFactor) / zoomFactor));
                    graph.
                    CalculateOffset(_point).
                    SetPreviusPoint(_point).
                    Move(_point);
                    if (typeof(IRectangle).IsAssignableFrom(graph.GetType()))
                    {
                        ((IRectangle)graph).Rotate(_point);
                    }
                });
                Bord.Invalidate();
            };
            btnFit.ItemClick += (s, e) =>
            {
                zoomFactor = 1.0f;
                focusPoint = new Point(0, 0);
                Bord.Invalidate();
            };
            trkZoom.EditValueChanged += (s, e) => 
            {
                float oldZoomFactor = zoomFactor;
                zoomFactor = (float)Math.Pow(1.1f, (int)trkZoom.EditValue);
                PointF viewCenter = new PointF(Bord.Width / 2f / oldZoomFactor - focusPoint.X, Bord.Height / 2f / oldZoomFactor - focusPoint.Y);
                focusPoint = new PointF(Bord.Width / 2f / zoomFactor - viewCenter.X, Bord.Height / 2f / zoomFactor - viewCenter.Y);

                Bord.Invalidate();
            };
        }


        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo aProp =
                typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)!;
            aProp.SetValue(control, true, null);

        }
        public static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            // Top-left corner
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            // Top-right corner
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            // Bottom-right corner
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            // Bottom-left corner
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            // Close the figure
            path.CloseFigure();

            return path;
        }
        public void DrawRect(Graphics g)
        {
            int _height = 500;
            int _width = 950;
            Rectangle rect = new Rectangle((Bord.Width / 2) - (_width / 2), (Bord.Height / 2) - (_height / 2), _width, _height);
            GraphicsPath path = GetRoundedRectanglePath(rect, 20);

            // Draw the shadow
            Rectangle shadowRect = new Rectangle((Bord.Width / 2) - (_width / 2) + 10, (Bord.Height / 2) - (_height / 2) + 10, rect.Width + 2 * 1 * 1, rect.Height + 2 * 1 * 1);
            GraphicsPath shadowPath = GetRoundedRectanglePath(shadowRect, 20);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            //DrawShadow(e.Graphics,rect, 3, 3);

            // Draw the rectangle
            using (Brush brush = new SolidBrush(Color.White))
            {
                g.FillPath(brush, path);
            }

            // Draw the border of the rounded rectangle
            using (Pen pen = new Pen(Color.White, 1))
            {
                g.DrawPath(pen, path);
            }
        }
        private void DrawShadow(Graphics g, Rectangle rect, int shadowSize, int blurRadius)
        {
            Rectangle shadowRect = new Rectangle(rect.X + shadowSize, rect.Y + shadowSize, rect.Width, rect.Height);
            GraphicsPath shadowPath = GetRoundedRectanglePath(shadowRect, 15);

            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                for (float offset = 1; offset <= blurRadius; offset++)
                {
                    using (GraphicsPath path = (GraphicsPath)shadowPath.Clone())
                    {
                        path.Transform(new Matrix(1, 0, 0, 1, offset, offset));
                        g.FillPath(new SolidBrush(Color.FromArgb((int)(200/offset),0,0,0)), path);
                    }
                }
            }
        }

        public void IText_TextChanged(object? sender, PointF e)
        {
                var _point1 = new Point((int)((e.X + focusPoint.X) * zoomFactor), (int)((e.Y + focusPoint.Y) * zoomFactor));

            roundedTextBox = new RoundedTextBox((IText)sender!, size: new Size(200, 50))
            {
                Location = new Point(_point1.X, _point1.Y),
                Parent = this
            };

                roundedTextBox.Invalidate();

                Bord.Controls.Add(roundedTextBox);
        }


    }
}