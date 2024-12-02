using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.GraphicManager
{
    public class GraphicElementsEvents
    {
        private Control _ctrl;
        private IGraphic _graphic;
        public void BindEvent(IGraphic graphic , Control ctrl)
        {
            _ctrl = ctrl;
            _graphic = graphic;
            graphic.CursorChangeRequested += Graphic_CursorChangeRequested;
        }

        private void Graphic_CursorChangeRequested(object? sender, CursorChangeRequestedArgs e)
        {
            switch (e.Anchor)
            {
                case Entities.Anchor.LeftTop:
                    _ctrl.Cursor = Cursors.PanNW;
                    break;
                case Entities.Anchor.RightBottom:
                    _ctrl.Cursor = Cursors.PanSE;
                    break;
                case Entities.Anchor.None:
                    _ctrl.Cursor = Cursors.Default;
                    break;
                default:
                    _ctrl.Cursor = Cursors.Default;
                    break;
            }
        }
    }
}
