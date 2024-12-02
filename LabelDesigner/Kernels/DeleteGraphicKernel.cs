using DevExpress.Mvvm.Native;
using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using System.Diagnostics;

namespace LabelDesigner.Kernels
{
    public class DeleteGraphicKernel(Control? ctrl , IList<IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;
        private bool _canExcute = false;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Execution(object e)
        {
            if (_canExcute)
            {
                if((Keys)e == Keys.Delete)
                {
                    _graphics.Where(n => n.IsSelected).ToList().ForEach(graph =>
                    {
                        _graphics.Remove(graph);
                    });
                    _ctrl.Invalidate();
                }
            }
            return this;
        }

        public IKernel Start()
        {
            _canExcute = true;        
            return this;
        }

        public IKernel Stop()
        {
            _canExcute = false;
            return this;
        }
    }
}
