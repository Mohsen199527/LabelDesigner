using DevExpress.Data.Helpers;
using DevExpress.Utils.DirectXPaint;
using DevExpress.Utils.Extensions;
using LabelDesigner.Components;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager;
using LabelDesigner.GraphicManager.Events;

namespace LabelDesigner.Kernels
{
    public class DrawingKernel : IKernel
    {
        private cLabel? _label { get; }
        private IList<IGraphic> _graphics { get; }
        public IEventBroker _eventBroker { get; }
        private Control? _ctrl { get; }


        public DrawingKernel(Control? ctrl ,cLabel? label , IList<IGraphic> graphics , IEventBroker eventBroker)
        {
            _ctrl = ctrl;
            _label = label;
            _graphics = graphics;
            _eventBroker = eventBroker;
        }

        public IKernel Initialize()
        {
            return this;
        }

        public IKernel Start()
        {

            if (_ctrl is not null)
            {
                _ctrl.Paint += _ctrl_Paint;
            }
            _eventBroker.RoundedTextBox_Request += _eventBroker_RoundedTextBox_Request;
            return this;
        }
        private RoundedTextBox? _roundedTextBox;
        private void _eventBroker_RoundedTextBox_Request(object? sender, RoundedTextBox e)
        {
            _roundedTextBox = e;
        }

        public IKernel Stop()
        {
            if(_ctrl is not null)
            {
                _ctrl.Paint -= _ctrl_Paint;
            }
            return this;
        }


        private void _ctrl_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            GraphicMode.SetGraphicMode(GraphicMode.Quality.High, g);
            g.ScaleTransform(PanAndZoomManager.Zoom, PanAndZoomManager.Zoom);
            g.TranslateTransform(PanAndZoomManager.FocusPoint.X, PanAndZoomManager.FocusPoint.Y);
            _label?.DrawRect(g);
            _graphics.ForEach(graph => graph.Draw(e.Graphics));
            if (_ctrl?.Controls.Contains(_roundedTextBox) ?? false)
            {
                var _point = new Point((int)((_roundedTextBox!.Location.X + 15 - PanAndZoomManager.FocusPoint.X * PanAndZoomManager.Zoom) / PanAndZoomManager.Zoom), (int)((_roundedTextBox!.Location.Y + 15 - PanAndZoomManager.FocusPoint.Y * PanAndZoomManager.Zoom) / PanAndZoomManager.Zoom));
                ShadowRectangle.Do(g, _point, PanAndZoomManager.Zoom, _roundedTextBox.Size.Width, _roundedTextBox.Size.Height);
            }
            SelecterRectangle.Draw(g);
        }

        public IKernel Execution(object e)
        {
            return this;
        }
    }
}
