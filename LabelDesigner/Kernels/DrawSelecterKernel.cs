using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    public class DrawSelecterKernel(Control? ctrl, IList<Entities.IGraphic> graphics , IDrawSelecterNotify drawSelecterNotify) : IKernel
    {
        public Control? _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;
        public IDrawSelecterNotify _drawSelecterNotify { get; } = drawSelecterNotify;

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
            _drawSelecterNotify.DrawSelecterRequested += _drawSelecterNotify_DrawSelecterRequested;
            return this;
        }

        private void _drawSelecterNotify_DrawSelecterRequested(object? sender, DrawSelecterRequestedArgs e)
        {
            if (e.DrawSelecter == DrawSelecter.Yes && !(Control.ModifierKeys == Keys.Control))
            {
                SelecterRectangle.DrawSelect = true;
                SelecterRectangle.SetStartPoint(e.MouseLocation);
                SelecterRectangle.SetLastPoint(e.MouseLocation);
            }
        }

        private void _ctrl_MouseMove(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalculatePosition(e.Location);
            SelecterRectangle.SetLastPoint(mousePositionAffected);
            SelecterRectangle.Detect(_graphics);
            _ctrl?.Invalidate();
        }

        public IKernel Stop()
        {
            if(_ctrl is not null)
            {
                _ctrl.MouseMove -= _ctrl_MouseMove;
            }
            _drawSelecterNotify.DrawSelecterRequested -= _drawSelecterNotify_DrawSelecterRequested;
            return this;
        }
    }

}
