using LabelDesigner.GraphicManager.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public class DirectionalKeyKernel(Control ctrl , Control frm) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public Control _frm { get; } = frm;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _frm.KeyDown += _frm_KeyDown;
            return this;
        }

        private void _frm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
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
            _ctrl.Invalidate();
        }

        public IKernel Stop()
        {
            _frm.KeyDown -= _frm_KeyDown;
            return this;
        }
    }
}
