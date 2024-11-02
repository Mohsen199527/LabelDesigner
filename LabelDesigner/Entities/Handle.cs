namespace LabelDesigner.Entities
{
    public class Handle
    {
        private readonly Graphics graphic;
        public Anchor Anchor { get; }

        public Handle(RectangleF rect, Brush brush, Graphics graphic, Anchor anchor)
        {
            Rect = rect;
            Brush = brush;
            this.graphic = graphic;
            Anchor = anchor;
        }

        public void Draw()
        {
            graphic.DrawEllipse(new Pen(new SolidBrush(Color.Red)), Rect);
            graphic.FillEllipse(Brush, Rect);
        }

        public RectangleF Rect { get; }
        private Brush Brush { get; }
    }
}
