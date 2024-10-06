using LabelDesigner.GraphicManager.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.GraphicManager.Events
{
    public struct GraphicKeyboard
    {
        public static float Steps { get; set; } = 150.0f;
        public static void Left() => PanAndZoomManager.FocusPoint.X -= Steps;
        public static void Right() => PanAndZoomManager.FocusPoint.X += Steps;
        public static void Up() => PanAndZoomManager.FocusPoint.Y -= Steps;
        public static void Down() => PanAndZoomManager.FocusPoint.Y += Steps;
    }
}
