using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    public class DrawSelecterKernel(Control ctrl, IList<Entities.IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            _ctrl.MouseMove += _ctrl_MouseMove;
            return this;
        }

        private void _ctrl_MouseMove(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
            SelecterRectangle.SetLastPoint(mousePositionAffected);
            SelecterRectangle.Detect(_graphics);
            _ctrl.Invalidate();
        }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            
            if (!_graphics.Any(n=> n.IsSelected) && !(Control.ModifierKeys == Keys.Control))
            {
                PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
                SelecterRectangle.DrawSelect = true;
                SelecterRectangle.SetStartPoint(mousePositionAffected);
                SelecterRectangle.SetLastPoint(mousePositionAffected);
            }       
        }

        public IKernel Stop()
        {
            _ctrl.MouseDown -= _ctrl_MouseDown;
            _ctrl.MouseMove -= _ctrl_MouseMove;
            return this;
        }
    }

    public interface IDrawSelecterKernels : IKernel
    {
        void MouseEventHandler(object sender, MouseEventArgs e);
    }

}
