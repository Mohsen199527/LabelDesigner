using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.Kernels;
using LabelDesigner.UI_Models;
namespace LabelDesigner
{
    public class ViewModel 
    {
        private List<Entities.IGraphic> _graphicList = new List<Entities.IGraphic>();
        private cLabel _clabel = cLabel.GetInstance();
        public EventBroker EventBroker { get; } 
        public UITextModel UITextModel { get; }
        public UIPrinterModel UIPrinterModel { get; }
        public UICommandsModel UICommandsModel { get; }
        public UIZoomPanModel UIZoomPanModel { get; }
        public UIShapeModel UIShapeModel { get; }
        public UIBarcodeModel UIBarcodeModel { get; }
        public Control _ctrl { get; }
        public Form _form { get; }
        public IList<IKernel>? _kernels { get; private set; }

        public ViewModel(Control ctrl , Form form)
        {
            _ctrl = ctrl;
            _form = form;
            EventBroker = new EventBroker(_graphicList);
            UIPrinterModel = new UIPrinterModel();
            UITextModel = new UITextModel(EventBroker);
            UICommandsModel = new UICommandsModel(EventBroker);
            UIZoomPanModel = new UIZoomPanModel(EventBroker);
            UIShapeModel = new UIShapeModel(EventBroker);
            UIBarcodeModel = new UIBarcodeModel(EventBroker);
            InitMicroKernels();
            StartKernels();
            _clabel.BordWidth = _ctrl.Width;
            _clabel.BordHeight = _ctrl.Height;
        }

        public void InitMicroKernels()
        {
            var _drawingKernel = new DrawingKernel(ctrl: _ctrl,
                                                   label: _clabel,
                                                   graphics: _graphicList,
                                                   eventBroker:EventBroker);
            var _drawGraphicKernel = new DrawGraphicKernel(ctrl: _ctrl,
                                                           notifier: UICommandsModel,
                                                           graphics: _graphicList ,
                                                           eventBroker:EventBroker);
            var _selectElementKernel = new SelectElementKernel(ctrl: _ctrl,
                                                               graphics: _graphicList ,
                                                               eventBroker: EventBroker);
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
            _kernels?.Add(new ScrollGraphicKernel(ctrl: _ctrl,
                                                  eventBroker: EventBroker));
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
        event EventHandler<RoundedTextBox>? RoundedTextBox_Request;
        void RoundedTextBox_Invoking(RoundedTextBox roundedTextBox);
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
            }
        }

        public void RoundedTextBox_Invoking(RoundedTextBox roundedTextBox)
        {
            this.RoundedTextBox_Request?.Invoke(new object() , roundedTextBox);
        }

    }

    public class BarcodeType(Image? barcodeImage , string? typeName)
    {
        public Image? BarcodeImage { get; set; } = barcodeImage;
        public string? typename { get; set; } = typeName;
    }

}
