using LabelDesigner.GraphicManager.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public class DirectionalKeyKernel(Control? ctrl , Control? frm = null) : IKernel
    {
        public Control? _ctrl { get; } = ctrl;
        public Control? _frm { get; } = frm;
        private bool _canExecute = false;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _canExecute = true;
            return this;
        }

        public IKernel Execution(object e)
        {
            if (_canExecute)
            {
                switch ((Keys)e)
                {
                    case Keys.Left:
                        GraphicKeyboard.Left();
                        break;
                    case Keys.Right:
                        GraphicKeyboard.Right();
                        break;
                    case Keys.Up:
                        GraphicKeyboard.Up();
                        break;
                    case Keys.Down:
                        GraphicKeyboard.Down();
                        break;
                    default:
                        break;
                }
            }
            _ctrl?.Invalidate();
            return this;
        }

        public IKernel Stop()
        {
            _canExecute = false;
            return this;
        }

    }
}
