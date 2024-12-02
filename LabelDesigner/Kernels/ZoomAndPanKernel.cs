using LabelDesigner.GraphicManager.Events;
namespace LabelDesigner.Kernels
{
    public class ZoomAndPanKernel(Control? ctrl) : IKernel
    {
        public Control? _ctrl { get; } = ctrl;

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
                _ctrl.MouseWheel += _ctrl_MouseWheel;
            }

            return this;
        }

        private void _ctrl_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {
                PanAndZoomManager.ZoomIn();
            }
            else
            {
                PanAndZoomManager.ZoomOut();
            }
            PanAndZoomManager.AdjustFocusPointInScale(new PointF(e.X, e.Y));
            _ctrl?.Invalidate();
        }

        public IKernel Stop()
        {
            if (_ctrl is not null)
            {
                _ctrl.MouseWheel -= _ctrl_MouseWheel;
            }
            return this;
        }
    }
}
