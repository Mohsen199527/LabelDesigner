using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;
using System.IO;
namespace LabelDesigner.Kernels
{
    public class DrawGraphicKernel(Control? ctrl, IDrawRequest notifier ,IEventBroker eventBroker ,  IList<IGraphic> graphics) : IKernel
    {
        private Control? _ctrl { get; } = ctrl;
        public IDrawRequest _notifier { get; } = notifier;
        public IEventBroker _eventBroker { get; } = eventBroker;
        private IList<IGraphic> _graphics { get; } = graphics;
        private RoundedTextBox? _roundedTextBox;
        private Type? _type ;
        private bool _canDraw = false;

        public event EventHandler? NotifyCompleteDraw;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Execution(object e)
        {
            return this;
        }

        public IKernel Start()
        {
            if(_ctrl is not null)
            {
                _ctrl.MouseDown += _ctrl_MouseDown;
            }
            _notifier.DrawRequested += _notifier_DrawRequested;
            _eventBroker.CancelDraw_Request += _eventBroker_CancelDraw_Request;
            return this;
        }

        private void _eventBroker_CancelDraw_Request(object? sender, EventArgs e) { _canDraw = false; _type = null; }

        private void _notifier_DrawRequested(object? sender, Type e) { _canDraw = true; _type = e; }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            CleanupRoundedTextBoxes();
            if (e.Button == MouseButtons.Left && Control.ModifierKeys != Keys.Control && _canDraw)
            {
                PointF mousePositionAffected = GraphicCalculation.CalculatePosition(e.Location);
                HandleDrawing(mousePositionAffected);
                _ctrl?.Invalidate();
                _canDraw = false;
            }
        }

        private void CleanupRoundedTextBoxes()
        {
            // logic of this function based if mousedown on controls will't fire this event just if on label 
            foreach (RoundedTextBox rtb in _ctrl?.Controls.OfType<RoundedTextBox>().ToList() ?? new())
            {
                rtb.Dispose();
                _ctrl?.Controls.Remove(rtb);
            }
            _ctrl?.Invalidate();
        }

        private void HandleDrawing(PointF mousePosition)
        {
            if(_type is not null) 
            { 
                var _graphic = CreateGraphicInstance(_type, mousePosition);
                if (_graphic is not null)
                {
                    _graphics?.Add(_graphic);
                }
            }
        }

        public IKernel Stop()
        {
            if(_ctrl is not null)
            {
                _ctrl.MouseDown -= _ctrl_MouseDown;
            }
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

        private void CursorChangeRequested(object? sender, CursorChangeRequestedArgs e)
        {
            if (_ctrl is not null)
            {
                switch (e.Anchor)
                {
                    case Entities.Anchor.LeftTop:
                        if (e.Mode == Mode.Rotate)
                        {
                            _ctrl.Cursor = new Cursor(new MemoryStream(Resource.Rotate_cur));
                        }
                        else
                        {
                            _ctrl.Cursor = Cursors.PanNW;
                        }
                        break;
                    case Entities.Anchor.RightBottom:
                        _ctrl.Cursor = Cursors.PanSE;
                        break;
                    case Entities.Anchor.None:
                        if(e.Mode == Mode.Move)
                        {
                            _ctrl.Cursor = Cursors.SizeAll;
                        }
                        else
                        {
                            _ctrl.Cursor = Cursors.Default;
                        }
                        break;
                    default:
                        _ctrl.Cursor = Cursors.Default;
                        break;
                }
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
            _ctrl?.Controls.Add(_roundedTextBox);
            _eventBroker.RoundedTextBox_Invoking(_roundedTextBox);
        }

    }
}
