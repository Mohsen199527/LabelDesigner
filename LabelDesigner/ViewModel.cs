using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.Kernels;
namespace LabelDesigner
{
    public class ViewModel 
    {
        private List<Entities.IGraphic> _graphicList = new List<Entities.IGraphic>();
        private cLabel _clabel = cLabel.GetInstance();
        private EventBroker _eventBroker;

        public Control _ctrl { get; }
        public Form _form { get; }
        public IList<IKernel>? _kernels { get; private set; }

        public ViewModel(Control ctrl , Form form)
        {
            _ctrl = ctrl;
            _form = form;
            _eventBroker = new(_graphicList ,(IItemSelected)_form);
            InitMicroKernels();
            StartKernels();
            _clabel.BordWidth = _ctrl.Width;
            _clabel.BordHeight = _ctrl.Height;
        }

        public void InitMicroKernels()
        {
            var _drawingKernel = new DrawingKernel(ctrl: _ctrl,
                                                   label: _clabel,
                                                   graphics: _graphicList);
            var _drawGraphicKernel = new DrawGraphicKernel(ctrl: _ctrl,
                                                           notifier: (IModeChangeNotifier)_form,
                                                           graphics: _graphicList);
            var _selectElementKernel = new SelectElementKernel(ctrl: _ctrl,
                                                               graphics: _graphicList ,
                                                               eventBroker: _eventBroker);
            _kernels = new List<IKernel>(); 
            _kernels?.Add(new DirectionalKeyKernel(frm: _form, ctrl: _ctrl));
            _kernels?.Add(new MoveBordKernel(ctrl:_ctrl));
            _kernels?.Add(new ZoomAndPanKernel(ctrl: _ctrl));
            _kernels?.Add(_drawGraphicKernel);
            _kernels?.Add(_selectElementKernel);
            _kernels?.Add(new MouseReleaseKernel(ctrl: _ctrl, graphics: _graphicList));
            _kernels?.Add(new MoveElementKernel(ctrl: _ctrl, graphics: _graphicList));
            _kernels?.Add(new DrawSelecterKernel(ctrl: _ctrl, graphics: _graphicList , drawSelecterNotify: (IDrawSelecterNotify)_selectElementKernel));
            _kernels?.Add(_drawingKernel);
            _kernels?.Add(new DeleteGraphicKernel(ctrl: _form, graphics: _graphicList));
        }

        public void StartKernels()
        {
            foreach (var kernel in _kernels!)
            {
                kernel.Start();
            }
        }

        public void StopKernels()
        {
            foreach (var kernel in _kernels!)
            {
                kernel.Stop();
            }
        }
    }

    public interface IModeChangeNotifier
    {
        event EventHandler<Type> DrawRequested;
        event EventHandler MoveLabelRequested;
        event EventHandler SelectElementRequested;
    }

    public interface IItemSelected
    {
        void ItemSelectedHandler(object? sender, EventArgs e);
        void ItemDeselectedHandler(object? sender, EventArgs e);
    }

    public interface IDrawSelecterNotify
    {
        event EventHandler<DrawSelecterRequestedArgs> DrawSelecterRequested;
    }
    public record DrawSelecterRequestedArgs(DrawSelecter DrawSelecter , PointF MouseLocation);
    public enum DrawSelecter
    {
        Yes = 1 , No = 2,
    }

    public interface IEventBroker
    {
        event EventHandler? TextGraphic_Selected;
        event EventHandler? LineGraphic_Selected;
        event EventHandler? RectangleGraphic_Selected;
        event EventHandler? TextGraphics_Selected;
        event EventHandler? LineGraphics_Selected;
        event EventHandler? RectangleGraphics_Selected;
        void InvokeSelectionSetting();
    }

    public class EventBroker(IList<IGraphic> graphics , IItemSelected itemSelected) : IEventBroker
    {
        private IList<IGraphic> _graphics { get; } = graphics;
        public IItemSelected _itemSelected { get; } = itemSelected;

        public event EventHandler? TextGraphic_Selected;
        public event EventHandler? LineGraphic_Selected;
        public event EventHandler? RectangleGraphic_Selected;
        public event EventHandler? TextGraphics_Selected;
        public event EventHandler? LineGraphics_Selected;
        public event EventHandler? RectangleGraphics_Selected;

        public void InvokeSelectionSetting()
        {
         // check if selected multi or single

         if (_graphics.Where(n=>n.IsSelected).Count() == 1)
            {
                IGraphic? _graphic = _graphics.FirstOrDefault(n => n.IsSelected);
                // get type of 
                Type _type = _graphic.GetType();
                switch (_type?.Name)
                {
                    case nameof(cLine):
                        _itemSelected.ItemSelectedHandler(_graphic, EventArgs.Empty);
                        LineGraphic_Selected?.Invoke((cLine)_graphic, EventArgs.Empty);
                        break;
                    case nameof(cRectangle):

                        RectangleGraphics_Selected?.Invoke((cRectangle)_graphic, EventArgs.Empty);
                        break;
                    case nameof(cText):

                        TextGraphic_Selected?.Invoke((cText)_graphic, EventArgs.Empty);
                        break;
                    default:
                        break;
                }

            }
        }
    }

}
