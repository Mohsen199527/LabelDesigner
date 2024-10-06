using DevExpress.XtraCharts.Designer.Native;
using DevExpress.XtraEditors.Controls;
using LabelDesigner.GraphicManager;
using LabelDesigner.Kernels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner
{
    public class ViewModel : INotifyCompleteDraw
    {
        // create 2 events form pub and kernels are sub 
        // when one press any shape button then raise Draw event 
        // when press ctrl with mouse left btn
        // in mouse up or key up then reset 
        private List<Entities.IGraphic> _graphicList = new List<Entities.IGraphic>();
        private cLabel _clabel = cLabel.GetInstance();

        public event EventHandler NotifyCompleteDraw;

        public Control _ctrl { get; }
        public Form _form { get; }
        public IList<IKernel>? _kernels { get; private set; }

        public ViewModel(Control ctrl , Form form)
        {
            _ctrl = ctrl;
            _form = form;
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
            _kernels = new List<IKernel>(); 
            _kernels?.Add(_drawingKernel);
            _kernels?.Add(new MoveBordKernel(ctrl:_ctrl));
            _kernels?.Add(new DirectionalKeyKernel(frm: _form, ctrl: _ctrl));
            _kernels?.Add(new ZoomAndPanKernel(ctrl: _ctrl));
            _kernels?.Add(new MouseReleaseKernel(ctrl: _ctrl, graphics: _graphicList));
            _kernels?.Add(_drawGraphicKernel);
            _kernels?.Add(new SelectElementKernel(ctrl: _ctrl, graphics: _graphicList));
            _kernels?.Add(new MoveElementKernel(ctrl: _ctrl, graphics: _graphicList));
            _drawGraphicKernel.NotifyCompleteDraw += _drawGraphicKernel_NotifyCompleteDraw;
        }

        private void _drawGraphicKernel_NotifyCompleteDraw(object? sender, EventArgs e)
        {
            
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

    public interface INotifyCompleteDraw
    {
        event EventHandler NotifyCompleteDraw;
    }

    public enum Element
    {
        Line = 1,
        Circle = 2,
        Rectangle = 3,
    }

}
