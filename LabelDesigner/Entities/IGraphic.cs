namespace LabelDesigner.Entities
{
    public interface IGraphic
    { 
        IGraphic Draw(Graphics g);
        IGraphic Move(PointF p);
        IGraphic Scale(PointF p);
        PointF Center { get; }
        bool Contains(PointF p);
        bool IsSelected { get; set; }
        bool UnderGrouping { get; set; }
        PointF PreviusPoint { get; set; }
        PointF Offset { get; set; }
        Anchor Anchor { get; set; }
        RectangleF Boundry { get; }
        Mode Mode { get; set; }
        DrawingMode DrawingMode { get; set; }
        SelectMode SelectMode { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        event EventHandler ItemSelected;
        event EventHandler ItemDeselected;
        event EventHandler<Anchor> CursorChangeRequested;
        abstract IGraphic GetInstance(PointF point);
        IGraphic BindEvent(EventHandler<PointF> handler) { return this; }
    }

    public enum Anchor 
    { 
        None = 8 ,
        Right = 0 ,
        MidRight = 1 ,
        Bottom = 2 ,
        MidBottom = 3 ,
        Left = 4 ,
        MidLeft = 5 ,
        Top = 6 ,
        MidTop = 7,
        RightTop = 9 ,
        LeftTop = 10 ,
        RightBottom = 11,
        LeftBottom = 12 ,
    }

    public enum Mode 
    { 
        Drawing = 0 ,
        Move = 1 , 
        Resize = 2 ,
        None = 3 ,
        Rotate = 4,
    }

    public enum DrawingMode
    {
        Solid = 1,
        Fill = 2,
    }

    public enum SelectMode
    {
        Single = 1,
        Grouping = 2,
    }

    public interface IRotate
    {
        PointF OffsetWithRotate { get; set; }
        public float RotateDegree { get; set; }
        IRectangle Rotate(PointF p);
    }

}
