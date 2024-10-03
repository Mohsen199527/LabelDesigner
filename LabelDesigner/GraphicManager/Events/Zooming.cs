using DevExpress.XtraRichEdit.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.GraphicManager.Events
{
    public struct Zooming
    {
        private static float PreviousZoom = 1.0f;
        public static float Zoom = 1.0f;
        public static PointF FocusPoint = new PointF(0f,0f);
        public static void ZoomIn() { PreviousZoom = Zoom; Zoom *= 1.1f; }
        public static void ZoomOut() { PreviousZoom = Zoom; Zoom /= 1.1f; }
        public static void AdjustFocusPoint(PointF point)
        {
            FocusPoint.X -= (float)point.X * (1 / PreviousZoom - 1 / Zoom);
            FocusPoint.Y -= (float)point.Y * (1 / PreviousZoom - 1 / Zoom);
        }
        public static void Rest()
        {
            PreviousZoom = Zoom = 1.0f;
            FocusPoint = new PointF(0f, 0f);
        }
    }
}
