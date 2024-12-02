namespace LabelDesigner.Entities
{
    public interface IRotate
    {
        PointF OffsetWithRotate { get; set; }
        public float RotateDegree { get; set; }
        IRectangle Rotate(PointF p);
    }



}
