using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.Kernels;
using LabelDesigner.UI_Models;
namespace LabelDesigner
{
    public class ViewModel 
    {
        private List<IGraphic> _graphicList = new List<IGraphic>();
        private cLabel _clabel = cLabel.GetInstance();
        public EventBroker EventBroker { get; } 

        public UITextModel UITextModel { get; }
        public UIPrinterModel UIPrinterModel { get; }
        public UICommandsModel UICommandsModel { get; }
        public UIZoomPanModel UIZoomPanModel { get; }
        public UIShapeModel UIShapeModel { get; }
        public UIBarcodeModel UIBarcodeModel { get; }

        public Control? _ctrl { get; }
        public Form? _form { get; }

        private IKernel? _drawingKernel;
        private IKernel? _drawGraphicKernel;
        private IKernel? _selectElementKernel;
        private IKernel? _deleteGraphicKernel;
        private IKernel? _directionalKeyKernel;
        private IKernel? _moveBordKernel;
        private IKernel? _zoomAndPanKernel;
        private IKernel? _mouseReleaseKernel;
        private IKernel? _moveElementKernel;
        private IKernel? _drawSelecterKernel;
        private IKernel? _scrollGraphicKernel;
        private IKernel? _cancelDrawKernel;
        public IList<IKernel>? _kernels { get; private set; }


        public Action<Keys>? DeleteAction { get; private set; }
        public Action<Keys>? DirectionalAction { get; private set; }
        public Action<Keys>? CancelDrawAction { get; private set; }

        public ViewModel(Control? ctrl , Form? form)
        {
            _form = form;
            _ctrl = ctrl;
            EventBroker = new EventBroker(_graphicList);
            UIPrinterModel = new UIPrinterModel();
            UITextModel = new UITextModel(EventBroker);
            UICommandsModel = new UICommandsModel(EventBroker);
            UIZoomPanModel = new UIZoomPanModel(EventBroker);
            UIShapeModel = new UIShapeModel(EventBroker);
            UIBarcodeModel = new UIBarcodeModel(EventBroker);
            InitMicroKernels();
            StartKernels();
            _clabel.BordWidth = _ctrl?.Width??100;
            _clabel.BordHeight = _ctrl?.Height??100;
            InitActions();
        }

        private void InitActions()
        {
            DeleteAction = (e) => _deleteGraphicKernel?.Execution(e);
            DirectionalAction = (e) => _directionalKeyKernel?.Execution(e);
            CancelDrawAction = (e) => _cancelDrawKernel?.Execution(e);
        }

        public void InitMicroKernels()
        {
            _drawingKernel = new DrawingKernel(ctrl: _ctrl,
                                     label: _clabel,
                                     graphics: _graphicList,
                                     eventBroker: EventBroker)
                                     .Initialize();

            _drawGraphicKernel = new DrawGraphicKernel(ctrl: _ctrl,
                                                       notifier: UICommandsModel,
                                                       graphics: _graphicList,
                                                       eventBroker: EventBroker)
                                                       .Initialize();

            _selectElementKernel = new SelectElementKernel(ctrl: _ctrl,
                                                           graphics: _graphicList,
                                                           eventBroker: EventBroker)
                                                           .Initialize();

            _deleteGraphicKernel = new DeleteGraphicKernel(ctrl: _form,
                                                           graphics: _graphicList)
                                                           .Initialize();

            _directionalKeyKernel = new DirectionalKeyKernel(ctrl: _ctrl)
                                                             .Initialize();

            _mouseReleaseKernel = new MouseReleaseKernel(ctrl: _ctrl,
                                                         graphics: _graphicList)
                                                         .Initialize();

            _moveElementKernel = new MoveElementKernel(ctrl: _ctrl,
                                                       graphics: _graphicList)
                                                       .Initialize();

            _drawSelecterKernel = new DrawSelecterKernel(ctrl: _ctrl,
                                                         graphics: _graphicList,
                                                         drawSelecterNotify: (IDrawSelecterNotify)_selectElementKernel)
                                                         .Initialize();

            _scrollGraphicKernel = new ScrollGraphicKernel(ctrl: _ctrl,
                                                           eventBroker: EventBroker)
                                                           .Initialize();

            _moveBordKernel = new MoveBordKernel(ctrl: _ctrl)
                                                 .Initialize();

            _zoomAndPanKernel = new ZoomAndPanKernel(ctrl: _ctrl)
                                                     .Initialize();

            _cancelDrawKernel = new CancelDrawKernel(ctrl: _ctrl,
                                                     eventBroker: EventBroker)
                                                     .Initialize();

            _kernels = new List<IKernel>
            {
                _directionalKeyKernel,
                _moveBordKernel,
                _zoomAndPanKernel,
                _drawGraphicKernel,
                _selectElementKernel,
                _mouseReleaseKernel,
                _moveElementKernel,
                _drawSelecterKernel,
                _drawingKernel,
                _deleteGraphicKernel,
                _scrollGraphicKernel,
                _cancelDrawKernel
            };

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
        event EventHandler MoveLabelRequested;
        event EventHandler SelectElementRequested;
    }

    public interface IDrawRequest
    {
        event EventHandler<Type> DrawRequested;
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
        event EventHandler<bool>? TextGraphic_Selected;
        event EventHandler? LineGraphic_Selected;
        event EventHandler? RectangleGraphic_Selected;
        event EventHandler? TextGraphics_Selected;
        event EventHandler? LineGraphics_Selected;
        event EventHandler? RectangleGraphics_Selected;
        event EventHandler? GraphicPosition_Selected;
        event EventHandler? BarcodeGraphic_Selected;
        public event EventHandler? CancelDraw_Request;
        event EventHandler<RoundedTextBox>? RoundedTextBox_Request;
        void RoundedTextBox_Invoking(RoundedTextBox roundedTextBox);
        void CancelDrawRequest_Invoking();
        void InvokeSelectionSetting();
    }

    public class EventBroker(IList<IGraphic> graphics) : IEventBroker
    {
        private IList<IGraphic> _graphics { get; } = graphics;

        public event EventHandler<bool>? TextGraphic_Selected;
        public event EventHandler? LineGraphic_Selected;
        public event EventHandler? RectangleGraphic_Selected;
        public event EventHandler? BarcodeGraphic_Selected;
        public event EventHandler? TextGraphics_Selected;
        public event EventHandler? LineGraphics_Selected;
        public event EventHandler? RectangleGraphics_Selected;
        public event EventHandler? GraphicPosition_Selected;
        public event EventHandler? CancelDraw_Request;
        public event EventHandler<RoundedTextBox>? RoundedTextBox_Request;

        public void InvokeSelectionSetting()
        { 
         if (_graphics.Where(n=>n.IsSelected).Count() == 1)
            {
                IGraphic? _graphic = _graphics.FirstOrDefault(n => n.IsSelected);
                Type _type = _graphic?.GetType() ?? throw new NullReferenceException();
                switch (_type?.Name)
                {
                    case nameof(cLine):
                        GraphicPosition_Selected?.Invoke(_graphic, EventArgs.Empty);
                        TextGraphic_Selected?.Invoke(cText.Empty, false);
                        LineGraphic_Selected?.Invoke((cLine)_graphic, EventArgs.Empty);
                        BarcodeGraphic_Selected?.Invoke(cBarCode.Empty, EventArgs.Empty);
                        break;
                    case nameof(cRectangle):
                        GraphicPosition_Selected?.Invoke(_graphic, EventArgs.Empty);
                        TextGraphic_Selected?.Invoke(cText.Empty, false);
                        BarcodeGraphic_Selected?.Invoke(cBarCode.Empty, EventArgs.Empty);
                        RectangleGraphics_Selected?.Invoke((cRectangle)_graphic, EventArgs.Empty);
                        break;
                    case nameof(cText):
                        BarcodeGraphic_Selected?.Invoke(cBarCode.Empty, EventArgs.Empty);
                        GraphicPosition_Selected?.Invoke(_graphic, EventArgs.Empty);
                        TextGraphic_Selected?.Invoke((cText)_graphic, true);
                        break;
                    case nameof(cBarCode):
                        BarcodeGraphic_Selected?.Invoke(_graphic, EventArgs.Empty);
                        TextGraphic_Selected?.Invoke(cText.Empty, false);
                        break;
                    default:
                        BarcodeGraphic_Selected?.Invoke(cBarCode.Empty, EventArgs.Empty);
                        TextGraphic_Selected?.Invoke(cText.Empty, false);
                        break;
                }
            }
            else
            {
                TextGraphic_Selected?.Invoke(cText.Empty, false);
                BarcodeGraphic_Selected?.Invoke(cBarCode.Empty, EventArgs.Empty);
            }
        }

        public void RoundedTextBox_Invoking(RoundedTextBox roundedTextBox) =>
                this.RoundedTextBox_Request?.Invoke(new object() , roundedTextBox);
        public void CancelDrawRequest_Invoking() => 
                this.CancelDraw_Request?.Invoke(new object(), EventArgs.Empty);

    }

    public class BarcodeType(Image? barcodeImage , string? typeName)
    {
        public Image? BarcodeImage { get; set; } = barcodeImage;
        public string? typename { get; set; } = typeName;
    }

    public class EmptyObject
    {
        public static EmptyObject Empty = new EmptyObject();
    }

}
