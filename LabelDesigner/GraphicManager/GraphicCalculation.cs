using DevExpress.XtraEditors.Repository;
using LabelDesigner.GraphicManager.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.GraphicManager
{
    public class GraphicCalculation
    {
        /// <summary>
        /// calculating the difference in the X and Y coordinates of the mouse cursor between
        /// the current position(e.Location) and the previous position(lastMousePosition).
        /// </summary>
        /// <param name="current"> current position of cursor</param>
        /// <param name="previous"> previous position of cursor</param>
        /// <returns></returns>
        public static Delta GetDetla(Point current , Point previous) 
        {
                return new Delta
                (
                    (current.X - previous.X) / PanAndZoomManager.Zoom,
                    (current.Y - previous.Y) / PanAndZoomManager.Zoom
                );
        }
        /// <summary>
        /// calculating the new position of the point (current) based on the current mouse location (current)
        /// and the focus point with respect to the zoom factor.
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static PointF CalculatePosition(Point point)
        {
            float x, y;
            x = point.X / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.X;
            y = point.Y / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.Y;
            return new PointF(x, y);
        }
        /// <summary>
        /// calculating the new position of the point (current) based on the current mouse location (current)
        /// and the focus point with respect to the zoom factor.
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static PointF CalcuatePosition(PointF point)
        {
            float x, y;
            x = point.X / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.X;
            y = point.Y / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.Y;
            return new PointF(x, y);
        }

    }
    /// <summary>
    /// structure for return values in encapsulation 
    /// </summary>
    public struct Delta
    {
        public float X { get; }
        public float Y { get; }
        public Delta(float x, float y) { X = x; Y = y; }
    }
}
