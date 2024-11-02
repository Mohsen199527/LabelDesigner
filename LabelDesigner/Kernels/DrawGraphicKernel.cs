using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;
namespace LabelDesigner.Kernels
{
    public class DrawGraphicKernel(Control ctrl, IDrawRequest notifier ,IEventBroker eventBroker ,  IList<IGraphic> graphics) : IKernel
    {
        private Control _ctrl { get; } = ctrl;
        public IDrawRequest _notifier { get; } = notifier;
        public IEventBroker _eventBroker { get; } = eventBroker;
        private IList<IGraphic> _graphics { get; } = graphics;
        private RoundedTextBox _roundedTextBox;
        private Type? _type;
        private bool _canDraw = false;

        public event EventHandler? NotifyCompleteDraw;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            _notifier.DrawRequested += _notifier_DrawRequested;
            return this;
        }

        private void _notifier_DrawRequested(object? sender, Type e) { _canDraw = true; _type = e; }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            CleanupRoundedTextBoxes();

            if (e.Button == MouseButtons.Left && Control.ModifierKeys != Keys.Control && _canDraw)
            {
                PointF mousePositionAffected = GraphicCalculation.CalculatePosition(e.Location);
                HandleDrawing(mousePositionAffected);
                _ctrl.Invalidate();
                _canDraw = false;
            }
        }

        private void CleanupRoundedTextBoxes()
        {
            foreach (RoundedTextBox rtb in _ctrl.Controls.OfType<RoundedTextBox>().ToList())
            {
                rtb.Dispose();
                _ctrl.Controls.Remove(rtb);
            }
            _ctrl.Refresh();
        }

        private void HandleDrawing(PointF mousePosition)
        {
            //bool isBarCodeType = _type?.Name == typeof(cBarCode).Name;
            //bool noSelectedBarCode = !_graphics.OfType<cBarCode>().Any(n => n.IsSelected);

            //if (!isBarCodeType || (isBarCodeType && noSelectedBarCode))
            //{
            //}
                _graphics?.Add(CreateGraphicInstance(_type, mousePosition));
        }

        public IKernel Stop()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            _notifier.DrawRequested -= _notifier_DrawRequested;
            return this;
        }

        private IGraphic? CreateGraphicInstance(Type graphicType, PointF point)
        {
            var graphicInstance = Activator.CreateInstance(graphicType) as IGraphic;
            if (graphicInstance != null)
            {
                var _instance = graphicInstance.GetInstance(point);
                _instance.CursorChangeRequested += CursorChangeRequested;

                //ItemSelected(_instance);
                //create custom event where called BindingEvent
                //and use to bind event from ui with object 
                if (_instance is ITextField _txt)
                {
                    _txt.TextChangeEventHandler += IText_TextChanged;
                }
                return _instance;
            }
            return null;
        }

        private void CursorChangeRequested(object? sender, Anchor e)
        {
            switch (e)
            {
                case Entities.Anchor.LeftTop:
                    _ctrl.Cursor = Cursors.PanNW;
                    break;
                case Entities.Anchor.RightBottom:
                    _ctrl.Cursor = Cursors.PanSE;
                    break;
                case Entities.Anchor.None:
                    _ctrl.Cursor = Cursors.Default;
                    break;
                default:
                    _ctrl.Cursor = Cursors.Default;
                    break;
            }
        }

        public void IText_TextChanged(object? sender, PointF e)
        {
            var _point1 = new Point((int)((e.X + PanAndZoomManager.FocusPoint.X) * PanAndZoomManager.Zoom), (int)((e.Y + PanAndZoomManager.FocusPoint.Y) * PanAndZoomManager.Zoom));
            _roundedTextBox = new RoundedTextBox((ITextField)sender!, size: new Size(200, 50))
            {
                Location = new Point((int)_point1.X, (int)_point1.Y),
                Parent = _ctrl
            };

            _roundedTextBox.Invalidate();
            _ctrl.Controls.Add(_roundedTextBox);
            _eventBroker.RoundedTextBox_Invoking(_roundedTextBox);
        }

    }
}
