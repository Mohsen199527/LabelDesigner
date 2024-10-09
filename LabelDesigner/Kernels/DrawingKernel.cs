using DevExpress.Utils.Extensions;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;

namespace LabelDesigner.Kernels
{
    public class DrawingKernel : IKernel
    {
        private cLabel _label { get; }
        private IList<IGraphic> _graphics { get; }
        private Control _ctrl { get; }


        public DrawingKernel(Control ctrl ,cLabel label , IList<IGraphic> graphics)
        {
            _ctrl = ctrl;
            _label = label;
            _graphics = graphics;
        }


        public IKernel Initialize()
        {
            return this;
        }


        public IKernel Start()
        {
            _ctrl.Paint += _ctrl_Paint;
            return this;
        }


        public IKernel Stop()
        {
            _ctrl.Paint -= _ctrl_Paint;
            return this;
        }


        private void _ctrl_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            GraphicMode.SetGraphicMode(GraphicMode.Quality.High, g);
            g.ScaleTransform(PanAndZoomManager.Zoom, PanAndZoomManager.Zoom);
            g.TranslateTransform(PanAndZoomManager.FocusPoint.X, PanAndZoomManager.FocusPoint.Y);
            _label.DrawRect(g);
            _graphics.ForEach(graph => graph.Draw(e.Graphics));
            SelecterRectangle.Draw(g);
        }
    }
}
