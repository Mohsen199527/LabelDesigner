using DevExpress.Mvvm.Native;
using DevExpress.XtraCharts.Designer.Native;
using DevExpress.XtraSpreadsheet.Internal;
using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public class MouseReleaseKernel(Control ctrl, IList<Entities.IGraphic> graphics) : IKernel
    {
        public Control _ctrl { get; } = ctrl;
        public IList<IGraphic> _graphics { get; } = graphics;

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {
            _ctrl.MouseUp += _ctrl_MouseUp;
            return this;
        }

        private void _ctrl_MouseUp(object? sender, MouseEventArgs e)
        {
            _graphics.ForEach(n => n.Mode = Mode.None);
            _ctrl.Cursor = Cursors.Default;
            _ctrl.Invalidate();
        }

        public IKernel Stop()
        {
            _ctrl.MouseUp -= _ctrl_MouseUp;
            return this;
        }
    }
}
