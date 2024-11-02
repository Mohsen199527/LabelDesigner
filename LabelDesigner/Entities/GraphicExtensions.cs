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
            if (g is IRotate _rotate)
                {
                    _rotate.OffsetWithRotate = new PointF(currentPoint.RotatePoint(g.Center, -((IRotate)g).RotateDegree).X - g.PreviusPoint.RotatePoint(g.Center, -((IRotate)g).RotateDegree).X,
                    currentPoint.RotatePoint(g.Center, -((IRotate)g).RotateDegree).Y - g.PreviusPoint.RotatePoint(g.Center, -((IRotate)g).RotateDegree).Y);
                }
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
