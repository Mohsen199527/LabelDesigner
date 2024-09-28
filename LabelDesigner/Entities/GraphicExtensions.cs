using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace LabelDesigner.Entities
{
    public static class GraphicExtensions
    {
        public static IGraphic CalculateOffset(this IGraphic g,
                                               PointF currentPoint)
        {
            if (g.IsSelected)
            {
            g.Offset = new PointF(currentPoint.X - g.PreviusPoint.X,
                                 currentPoint.Y - g.PreviusPoint.Y);
            }
            return g;
        }
        public static IGraphic SetPreviusPoint(this IGraphic g,
                                               PointF currentPoint)
        {
            g.PreviusPoint = currentPoint;
            return g;
        }

    }
}
