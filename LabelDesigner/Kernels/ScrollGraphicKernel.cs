using LabelDesigner.Components;
using System.Diagnostics;

namespace LabelDesigner.Kernels
{
    public class ScrollGraphicKernel(Control? ctrl, IEventBroker eventBroker) : IKernel
    {
        public Control? _ctrl { get; } = ctrl;
        public IEventBroker _eventBroker { get; } = eventBroker;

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
            if(_ctrl is not null)
            {
                _ctrl.MouseWheel += _ctrl_MouseWheel;
            }
            return this;
        }

        private void _ctrl_MouseWheel(object? sender, MouseEventArgs e)
        {
            if(_ctrl?.Controls.Count > 0)
            {
                _ctrl?.Controls.OfType<RoundedTextBox>().FirstOrDefault()?.Dispose();
                _ctrl?.Controls.OfType<RoundedTextBox>().ToList().Clear();
                GC.Collect();
            }
        }

        public IKernel Stop()
        {
            if (_ctrl is not null)
            {
                _ctrl.MouseWheel -= _ctrl_MouseWheel;
            }
            return this;
        }
    }
}
