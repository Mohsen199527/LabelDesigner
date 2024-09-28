namespace LabelDesigner.Entities
{
    public interface IRectangle
    {
        public PointF LeftTopPoint { get; set; }
        public PointF LeftBottomPoint { get; set; }
        public PointF RightTopPoint { get; set; }
        public PointF RightBottomPoint { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float RotateDegree { get; set; }
        IRectangle Rotate(PointF p);

    }
}