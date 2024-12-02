using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public class CancelDrawKernel(Control? ctrl , IEventBroker eventBroker):IKernel
    {
        public Control? _ctrl { get; } = ctrl;
        public IEventBroker _eventBroker { get; } = eventBroker;
        private bool _canExcute = false;

        public IKernel Execution(object e)
        {
            if (_canExcute)
            {
                if ((Keys)e == Keys.Escape)
                {
                    _eventBroker.CancelDrawRequest_Invoking();
                }
            }
            return this;
        }

        public IKernel Initialize()
        {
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
