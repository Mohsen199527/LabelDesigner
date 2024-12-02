using DevExpress.Mvvm.Native;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    internal class MoveElementKernel(Control? ctrl, IList<Entities.IGraphic> graphics) : IKernel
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
                _ctrl.MouseMove += _ctrl_MouseMove;
            }
            return this;
        }

        private void _ctrl_MouseMove(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalculatePosition(e.Location);
            ProcessGraphicsUnderGrouping(SelectMode.Grouping, mousePositionAffected);
            ProcessGraphics(SelectMode.Single, mousePositionAffected);
            _ctrl?.Invalidate();
        }

        public IKernel Stop()
        {
            if(_ctrl is not null)
            {
                _ctrl.MouseMove -= _ctrl_MouseMove;
            }
            return this;
        }

        private void ProcessGraphicsUnderGrouping(SelectMode selectMode, PointF mousePositionAffected)
        {
            var selectedGraphics = _graphics
                .Where(n => n.IsSelected && n.SelectMode == selectMode && !n.UnderGrouping)
                .ToList();

            foreach (var graph in selectedGraphics)
            {
                graph.CalculateOffset(mousePositionAffected)
                     .SetPreviusPoint(mousePositionAffected)
                     .Move(mousePositionAffected);

                if (graph is IRotate _rotate)
                {
                    _rotate.Rotate(mousePositionAffected);
                }
            }
        }

        private void ProcessGraphics(SelectMode selectMode, PointF mousePositionAffected)
        {
            var selectedGraphics = _graphics
                .Where(n => n.IsSelected && n.SelectMode == selectMode)
                .ToList();

            foreach (var graph in selectedGraphics)
            {
                graph.CalculateOffset(mousePositionAffected)
                     .SetPreviusPoint(mousePositionAffected)
                     .Move(mousePositionAffected);

                if (graph is IRotate _rotate)
                {
                    _rotate.Rotate(mousePositionAffected);
                }
            }
        }

    }
}
