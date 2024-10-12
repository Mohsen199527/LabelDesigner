using DevExpress.Mvvm.Native;
using LabelDesigner.Entities;

namespace LabelDesigner.Kernels
{
    public class DeleteGraphicKernel(Control ctrl , IList<IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.KeyDown += _ctrl_KeyDown;
            return this;
        }

        private void _ctrl_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                _graphics.Where(n => n.IsSelected).ToList().ForEach(graph =>
                    {
                        _graphics.Remove(graph);
                    });
            _ctrl.Invalidate();
            }
        }

        public IKernel Stop()
        {
            _ctrl.KeyDown -= _ctrl_KeyDown;
            return this;
        }
    }
}
