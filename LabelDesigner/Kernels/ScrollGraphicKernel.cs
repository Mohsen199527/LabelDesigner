using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public class ScrollGraphicKernel(Control ctrl, IEventBroker eventBroker) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IEventBroker _eventBroker { get; } = eventBroker;

        public IKernel Initialize()
        { return this; }

        public IKernel Start()
        {
            _ctrl.MouseWheel += _ctrl_MouseWheel;
            return this;
        }

        private void _ctrl_MouseWheel(object? sender, MouseEventArgs e)
        {
            _ctrl.Controls.Clear();
        }

        public IKernel Stop()
        {
            _ctrl.MouseWheel -= _ctrl_MouseWheel;
            return this;
        }
    }
}
