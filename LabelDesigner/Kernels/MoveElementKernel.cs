using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    internal class MoveElementKernel(Control ctrl, IList<Entities.IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseMove += _ctrl_MouseMove;
            return this;
        }

        private void _ctrl_MouseMove(object? sender, MouseEventArgs e)
        {
            _graphics.Where(n => n.IsSelected == true).ToList().ForEach(graph =>
            {
                PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
                graph.
                CalculateOffset(mousePositionAffected).
                SetPreviusPoint(mousePositionAffected).
                Move(mousePositionAffected);
                if (typeof(IRectangle).IsAssignableFrom(graph.GetType()))
                {
                    ((IRectangle)graph).Rotate(mousePositionAffected);
                }
                _ctrl.Invalidate();
            });
        }

        public IKernel Stop()
        {
            _ctrl.MouseMove -= _ctrl_MouseMove;
            return this;
        }
    }
}
