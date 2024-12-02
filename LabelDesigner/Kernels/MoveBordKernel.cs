using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;

namespace LabelDesigner.Kernels
{
    public class MoveBordKernel : IKernel
    {
        public Control? _ctrl { get; }
        public bool _canMoveBord { get; }
        private Point _lastMousePosition;
        public MoveBordKernel(Control? ctrl)
        {
            _ctrl = ctrl;
        }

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
            if (_ctrl is not null)
            {
                _ctrl.MouseDown += _ctrl_MouseDown;
                _ctrl.MouseMove += _ctrl_MouseMove;
            }
            return this;
        }

        private void _ctrl_MouseMove(object? sender, MouseEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control && e.Button == MouseButtons.Left)
            {
                PanAndZoomManager.AdjustFocusPointInMove(GraphicCalculation.GetDetla(e.Location,_lastMousePosition));
                _lastMousePosition = e.Location;
                _ctrl?.Invalidate();
            }
        }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            _lastMousePosition = e.Location;
        }

        public IKernel Stop()
        {
            if (_ctrl is not null)
            {
                _ctrl.MouseDown -= _ctrl_MouseDown;
                _ctrl.MouseMove -= _ctrl_MouseMove;
            }
            return this;        
        }
    }
}
