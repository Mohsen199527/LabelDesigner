using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
namespace LabelDesigner.Kernels
{
    public class DrawGraphicKernel(Control ctrl, IModeChangeNotifier notifier , IList<IGraphic> graphics) : IKernel , INotifyCompleteDraw
    {
        private Control _ctrl { get; } = ctrl;
        public IModeChangeNotifier _notifier { get; } = notifier;
        private IList<IGraphic> _graphics { get; } = graphics;
        private Type? _type;
        private bool _canDraw = false;

        public event EventHandler? NotifyCompleteDraw;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            _notifier.DrawRequested += _notifier_DrawRequested;
            return this;
        }

        private void _notifier_DrawRequested(object? sender, Type e) { _canDraw = true; _type = e; }

        private void _ctrl_MouseDown(object? sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left && !(Control.ModifierKeys == Keys.Control) && _canDraw)
            {
                PointF mousePositionAffected = GraphicCalculation.CalcuatePosition(e.Location);
                _graphics?.Add(CreateGraphicInstance(_type , mousePositionAffected));
                _ctrl.Invalidate();
                _canDraw = false;
                NotifyCompleteDraw?.Invoke(this, EventArgs.Empty);
            }
        }

        public IKernel Stop()
        {
            _ctrl.MouseDown += _ctrl_MouseDown;
            _notifier.DrawRequested -= _notifier_DrawRequested;
            return this;
        }

        private IGraphic? CreateGraphicInstance(Type graphicType, PointF point)
        {
            var graphicInstance = Activator.CreateInstance(graphicType) as IGraphic;
            if (graphicInstance != null)
            {
                var _instance = graphicInstance.GetInstance(point);
                _instance.CursorChangeRequested += CursorChangeRequested;
                return _instance;
            }
            return null;
        }

        private void CursorChangeRequested(object? sender, Anchor e)
        {
            switch (e)
            {
                case Entities.Anchor.LeftTop:
                    _ctrl.Cursor = Cursors.PanNW;
                    break;
                case Entities.Anchor.RightBottom:
                    _ctrl.Cursor = Cursors.PanSE;
                    break;
                case Entities.Anchor.None:
                    _ctrl.Cursor = Cursors.Default;
                    break;
                default:
                    _ctrl.Cursor = Cursors.Default;
                    break;
            }
        }
    }
}
