using DevExpress.Mvvm.Native;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    public class MouseReleaseKernel(Control? ctrl, IList<Entities.IGraphic> graphics) : IKernel
    {
        public Control? _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;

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
                _ctrl.MouseUp += _ctrl_MouseUp;
            }
            return this;
        }

        private void _ctrl_MouseUp(object? sender, MouseEventArgs e)
        {
            _graphics.ForEach(n => { n.Mode = Mode.None; n.UnderGrouping = false; });
            if(_ctrl is not null)
            {
                _ctrl.Cursor = Cursors.Default;
            }
            SelecterRectangle.DrawSelect = false;
            _ctrl?.Invalidate();
        }

        public IKernel Stop()
        {
            if (_ctrl is not null)
            {
                _ctrl.MouseUp -= _ctrl_MouseUp;
            }
            return this;
        }
    }
}
