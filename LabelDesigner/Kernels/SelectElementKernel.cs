using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    public class SelectElementKernel(Control ctrl, IList<IGraphic> graphics , IEventBroker eventBroker) : IKernel , IDrawSelecterNotify
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;
        public IEventBroker _eventBroker { get; } = eventBroker;

        public event EventHandler<DrawSelecterRequestedArgs>? DrawSelecterRequested;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            return this;
        }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
            if (e.Button == MouseButtons.Left && !(Control.ModifierKeys == Keys.Control))
            {
                if (_graphics.Where(n=> n.SelectMode == SelectMode.Grouping ).All(n=> !n.Contains(mousePositionAffected)))
                {
                    HandleSingleSelection(mousePositionAffected);
                }
                else
                {
                    HandleGroupingSelection(mousePositionAffected);
                }
            }
            _ctrl.Invalidate();
        }

        public IKernel Stop()
        {
            _ctrl.MouseDown -= _ctrl_MouseDown;
            return this;
        }
        //add manager for each type where work as notifier for UI controls to be enable or disable
        //based on if has one selected
        private void HandleSingleSelection(PointF mousePosition)
        {
            DrawSelecter drawSelecter = DrawSelecter.Yes;
            _graphics.ForEach(graph =>
            {
                if (graph.Contains(mousePosition))
                {
                    graph.PreviusPoint = mousePosition;
                    drawSelecter = DrawSelecter.No;
                }
                graph.SelectMode = SelectMode.Single;
            });
            _eventBroker.InvokeSelectionSetting();
            DrawSelecterRequested?.Invoke(this,new DrawSelecterRequestedArgs(drawSelecter, mousePosition));
        }

        private void HandleGroupingSelection(PointF mousePosition)
        {
            _graphics.Where(n => n.SelectMode == SelectMode.Grouping).ForEach(graph =>
            {
                graph.PreviusPoint = mousePosition;
                graph.Mode = Mode.Move;
                graph.IsSelected = true;
            });
        }

    }
}
