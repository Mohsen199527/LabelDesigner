using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;

namespace LabelDesigner.Kernels
{
    public class SelectElementKernel(Control? ctrl, IList<IGraphic> graphics , IEventBroker eventBroker) : IKernel , IDrawSelecterNotify
    {
        public Control? _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;
        public IEventBroker _eventBroker { get; } = eventBroker;

        public event EventHandler<DrawSelecterRequestedArgs>? DrawSelecterRequested;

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
            }
            return this;
        }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            PointF mousePositionAffected = GraphicCalculation.CalculatePosition(e.Location);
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
            if(e.Clicks > 1)
            {
                foreach (ITextField itxt in _graphics.Where(n => n.Contains(mousePositionAffected)).OfType<ITextField>())
                {
                    itxt.IsDoubleClickOn(mousePositionAffected);
                    _ctrl?.Invalidate();
                }
            }
            _eventBroker.InvokeSelectionSetting();
            _ctrl?.Invalidate();
        }

        public IKernel Stop()
        {
            if(_ctrl is not null)
            {
                _ctrl.MouseDown -= _ctrl_MouseDown;
            }
            return this;
        }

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
