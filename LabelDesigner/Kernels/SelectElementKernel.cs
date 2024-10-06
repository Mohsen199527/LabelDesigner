using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
namespace LabelDesigner.Kernels
{
    public class SelectElementKernel(Control ctrl, IList<IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;
        private bool _canMove = false;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            return this;
        }

        private void _notifier_DrawRequested(object? sender, Type e)
        {
            _canMove = false;
        }

        // make it awarance be mode of graphic object 
        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
            if (e.Button == MouseButtons.Left && !(Control.ModifierKeys == Keys.Control))
            {
                _graphics.ForEach(graph =>
                {
                    if (graph.Contains(mousePositionAffected))
                    {
                        graph.PreviusPoint = mousePositionAffected;
                    }
                });
                _ctrl.Invalidate();
            }
        }

        public IKernel Stop()
        {
            _ctrl.MouseDown -= _ctrl_MouseDown;
            return this;
        }
    }
}
