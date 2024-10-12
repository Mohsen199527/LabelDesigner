using DevExpress.Mvvm.Native;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.X509.Qualified;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraRichEdit.Import.EPub;
using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.Forms;
using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;
using LabelDesigner.Kernels;
using System.Data;
using System.Drawing.Drawing2D;

namespace LabelDesigner
{
    public partial class Main_frm : DevExpress.XtraBars.Ribbon.RibbonForm , IModeChangeNotifier , IItemSelected
    {
        private float zoomFactor = 1.0f;
        private PointF focusPoint = new PointF(0f, 0f);
        private bool moveBord = false;
        private Point lastMousePosition;
        private bool isDrawable = false;
        private List<Entities.IGraphic> GraphicList = new List<Entities.IGraphic>();
        private Type? graphicType;
        RoundedTextBox? roundedTextBox;
        LabelSettingsFrm? lblSettings;
        private cLabel _clabel = cLabel.GetInstance();
        private bool _downBtnBold = false;
        public ViewModel ViewModel { get; }
        public Main_frm()
        {
            InitializeComponent();
            LoadPrinters();
            this.DoubleBuffered = true;
            SetDoubleBuffered(Bord);
            _clabel.BordWidth = Bord.Width;
            _clabel.BordHeight = Bord.Height;
            bordKernel = new(ctrl: Bord, label: _clabel, graphics: GraphicList);
            moveBordKernel = new(ctrl: Bord);
            InitEvent();
            ViewModel = new ViewModel(Bord,
                                      this);

        }

        private void LoadPrinters()
        {
            foreach (var item in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                ((DevExpress.XtraEditors.Repository.RepositoryItemComboBox)barEditItem3.Edit).Items.Add(item.ToString());
            };
            barEditItem3.EditValue = System.Drawing.Printing.PrinterSettings.InstalledPrinters[0];
        }
        private DrawingKernel bordKernel;
        private MoveBordKernel moveBordKernel;

        public event EventHandler<Type> DrawRequested;
        public event EventHandler MoveLabelRequested;
        public event EventHandler SelectElementRequested;

        private void InitEvent()
        {
            SetupCheckBoxes();
            //bordKernel.Start();
            //Bord.Paint += (s, e) =>
            //{
            //    var g = e.Graphics;
            //    GraphicMode.SetGraphicMode(GraphicMode.Quality.High, g);
            //    g.ScaleTransform(Zooming.Zoom, Zooming.Zoom);
            //    g.TranslateTransform(Zooming.FocusPoint.X , Zooming.FocusPoint.Y);

            //    _clabel.DrawRect(g);
            //    GraphicList.ForEach(graph => graph.Draw(e.Graphics));

            //    if (Bord.Contains(roundedTextBox))
            //    {
            //        var _point = new Point((int)((roundedTextBox!.Location.X + 5 - focusPoint.X * zoomFactor) / zoomFactor), (int)((roundedTextBox!.Location.Y + 5 - focusPoint.Y * zoomFactor) / zoomFactor));

            //        ShadowRectangle.Do(g, _point, zoomFactor, roundedTextBox.Size.Width, roundedTextBox.Size.Height);
            //    }
            //    if (this.Contains(lblSettings))
            //    {
            //        var _point = new Point((int)((lblSettings!.Location.X + 5 - focusPoint.X * zoomFactor) / zoomFactor), (int)((lblSettings!.Location.Y + 5 - focusPoint.Y * zoomFactor) / zoomFactor));

            //        ShadowRectangle.Do(g, _point, zoomFactor, lblSettings.Size.Width, lblSettings.Size.Height);
            //    }
            //};


            //Bord.MouseWheel += (s, e) =>
            //{
            //    if (e.Delta > 0)
            //    {
            //        PanAndZoomManager.ZoomIn();
            //    }
            //    else
            //    {
            //        PanAndZoomManager.ZoomOut();
            //    }
            //    PanAndZoomManager.AdjustFocusPointInScale(new PointF(e.X, e.Y));
            //    Bord.Invalidate();
            //};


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
                if (lblSettings is not null && !(e.Location == lblSettings.Location))
                {
                    foreach (LabelSettingsFrm lbs in this.Controls.OfType<LabelSettingsFrm>())
                    {
                        lbs.Dispose();
                        this.Controls.Remove(lbs);
                    }
                    this.Refresh();
                }
                //var _point = new Point((int)((e.Location.X - focusPoint.X * zoomFactor) / zoomFactor), (int)((e.Location.Y - focusPoint.Y * zoomFactor) / zoomFactor));
                //PointF _point = GraphicCalculation.CalcuatePosition(e.Location);
                //var _movable = e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control;
                ////move label
                //if (_movable)
                //{
                //    moveBord = true;
                //    lastMousePosition = e.Location;
                //    Bord.Cursor = Cursors.SizeAll;
                //}
                //else
                //{
                //    moveBord = false;
                //    Bord.Cursor = Cursors.Default;
                //}
                //if (e.Clicks > 1)
                //{
                //    if (GraphicList.Any(n => n.Contains(_point)))
                //    {
                //        foreach (IText itxt in GraphicList.Where(n => n.Contains(_point)).OfType<IText>())
                //        {
                //            itxt.IsDoubleClickOn(_point);
                //            Bord.Invalidate();
                //        }
                //    }
                //    else
                //    {
                //        lblSettings = new LabelSettingsFrm();
                //        lblSettings.StartPosition = FormStartPosition.CenterParent;
                //        lblSettings.ShowDialog();
                //    }
                //}
                //else
                //{
                //    //draw controls
                //    if (e.Button == MouseButtons.Left && !_movable && isDrawable)
                //    {
                //        GraphicList.
                //        Add(CreateGraphicInstance(graphicType!, _point)!.
                //        BindEvent(IText_TextChanged));
                //        Bord.Invalidate();
                //    }

                //    //check if mouse down on it 
                //    if (e.Button == MouseButtons.Left && !_movable && !isDrawable)
                //    {
                //        GraphicList.ForEach(graph =>
                //        {
                //            if (graph.Contains(_point))
                //            {
                //                graph.PreviusPoint = _point;
                //            }
                //        });
                //        Bord.Invalidate();
                //    }
                //}
                //Bord.Invalidate();
            };
            //clear select from all controls where rest mode 
            // rest move bord(label)  and isdrawable(add new object)
            // at end invalidate to remove any shape for any another mode of object

            //Bord.MouseUp += (s, e) =>
            //{
            //    moveBord = false;
            //    isDrawable = false;
            //    Bord.Cursor = Cursors.Default;
            //    GraphicList.ForEach(graph => { graph.Mode = Mode.None; });
            //    Bord.Invalidate();
            //};

            //this.KeyDown += (s, e) =>
            //{
            //    //switch (e.KeyCode)
            //    //{
            //    //    case Keys.Left:
            //    //        GraphicKeyboard.Left();
            //    //        break;
            //    //    case Keys.Right:
            //    //        GraphicKeyboard.Right();
            //    //        break;
            //    //    case Keys.Up:
            //    //        GraphicKeyboard.Up();
            //    //        break;
            //    //    case Keys.Down:
            //    //         GraphicKeyboard.Down();
            //    //        break;
            //    //    default:
            //    //        break;
            //    //}
            //    //Bord.Invalidate();
            //};
            btnLine.ItemClick += (s, e) =>
            {
                isDrawable = true;
                DrawRequested?.Invoke(this, typeof(cLine));

                //graphicType = typeof(cLine);
                //GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnRectangle.ItemClick += (s, e) =>
            {
                isDrawable = true;
                DrawRequested?.Invoke(this, typeof(cRectangle));
                //graphicType = typeof(cRectangle);
                //GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnText.ItemClick += (s, e) =>
            {
                DrawRequested?.Invoke(this, typeof(cText));
                //isDrawable = true;
                //graphicType = typeof(cText);
                //GraphicList.ForEach(graph => graph.IsSelected = false);
            };
            btnLine.ItemDoubleClick += (s, e) =>
            {
                isDrawable = false;
                var oldZoomFactor = zoomFactor;
                var _point = new Point((int)(Bord.Width / 2f / oldZoomFactor - focusPoint.X), (int)(Bord.Height / 2f / oldZoomFactor - focusPoint.Y));
                GraphicList.Add(new cLine(_point, new Point(_point.X + 100, _point.Y + 100)) { PreviusPoint = _point, IsSelected = true, Mode = Mode.None });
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

                    var _point1 = new Point((int)((e.X + focusPoint.X) * zoomFactor), (int)((e.Y + focusPoint.Y) * zoomFactor));

                    roundedTextBox = new RoundedTextBox(_txt, size: new Size(200, 50))
                    {
                        Location = new Point(_point1.X, _point1.Y)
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

                ////if (moveBord)
                ////{
                ////    //adujst focus point when mouse move 
                ////    PanAndZoomManager.AdjustFocusPointInMove(GraphicCalculation.GetDetla(e.Location, lastMousePosition));
                ////    //var dx = (e.X - lastMousePosition.X) / zoomFactor;
                ////    //var dy = (e.Y - lastMousePosition.Y) / zoomFactor;
                ////    //focusPoint = new PointF(focusPoint.X + dx, focusPoint.Y + dy);
                ////    lastMousePosition = e.Location;
                ////    Bord.Invalidate();
                ////}
                //GraphicList.Where(n => n.IsSelected == true).ToList().ForEach(graph =>
                //{
                //    var dx = (e.X - lastMousePosition.X) / zoomFactor;
                //    var dy = (e.Y - lastMousePosition.Y) / zoomFactor;
                //    PointF _point = GraphicCalculation.CalcuatePosition(e.Location);
                //    //var _point = new Point((int)((e.Location.X - focusPoint.X * zoomFactor) / zoomFactor), (int)((e.Location.Y - focusPoint.Y * zoomFactor) / zoomFactor));
                //    graph.
                //    CalculateOffset(_point).
                //    SetPreviusPoint(_point).
                //    Move(_point);
                //    if (typeof(IRectangle).IsAssignableFrom(graph.GetType()))
                //    {
                //        ((IRectangle)graph).Rotate(_point);
                //    }
                //});
                //Bord.Invalidate();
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

        public void IText_TextChanged(object? sender, PointF e)
        {
            //var _point1 = new Point((int)((e.X + focusPoint.X) * zoomFactor), (int)((e.Y + focusPoint.Y) * zoomFactor));
            PointF _point1 = GraphicCalculation.CalcuatePosition(e);
            roundedTextBox = new RoundedTextBox((IText)sender!, size: new Size(200, 50))
            {
                Location = new Point((int)_point1.X, (int)_point1.Y),
                Parent = this
            };

            roundedTextBox.Invalidate();

            Bord.Controls.Add(roundedTextBox);
        }

        public IGraphic? CreateGraphicInstance(Type graphicType, PointF point)
        {
            var graphicInstance = Activator.CreateInstance(graphicType) as IGraphic;
            if (graphicInstance != null)
            {               
                var _instance = graphicInstance.GetInstance(point);
                _instance.ItemSelected += GraphicInstance_SelectedItemEvent;
                _instance.CursorChangeRequested += _instance_CursorChangeRequested;
                return _instance;
            }
            return null;
        }

        private void _instance_CursorChangeRequested(object? sender, Anchor e)
        {
            switch (e)
            {
                case Entities.Anchor.LeftTop:
                    Bord.Cursor = Cursors.PanNW;
                    break;
                case Entities.Anchor.RightBottom:
                    Bord.Cursor = Cursors.PanSE;
                    break;
                case Entities.Anchor.None:
                    Bord.Cursor = Cursors.Default;
                    break;
                default:
                    Bord.Cursor = Cursors.Default;
                    break;
            }
        }

        private void GraphicInstance_SelectedItemEvent(object? sender, EventArgs e)
        {
            chkBold.Checked = !chkBold.Checked;
        }

        private void SetupCheckBoxes()
        {
            // Subscribe all checkboxes to the same event handler
            chkCenterAlign.CheckedChanged += OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged += OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged += OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged += OnAlignCheckedChanged;
        }

        private void OnAlignCheckedChanged(object? sender, EventArgs e)
        {
            // Prevent further changes while this handler is running
            chkCenterAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged -= OnAlignCheckedChanged;

            // Cast sender to CheckBox
            BarCheckItem? current = sender as BarCheckItem;

            // Uncheck others based on the currently checked one
            if (current != null && current.Checked)
            {
                if (current != chkCenterAlign) chkCenterAlign.Checked = false;
                if (current != chkJustifyAlign) chkJustifyAlign.Checked = false;
                if (current != chkLeftAlign) chkLeftAlign.Checked = false;
                if (current != chkRightAlign) chkRightAlign.Checked = false;
            }

            // Re-attach the event handlers
            chkCenterAlign.CheckedChanged += OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged += OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged += OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged += OnAlignCheckedChanged;
        }

        public void ItemSelectedHandler(object? sender, EventArgs e)
        {
            FontGroupAlignmentRibbon.Enabled = false;
            FontGroupRibbon.Enabled = false;
        }

        public void ItemDeselectedHandler(object? sender, EventArgs e)
        {
            FontGroupAlignmentRibbon.Enabled = false;
            FontGroupRibbon.Enabled = false;
        }
    }
}