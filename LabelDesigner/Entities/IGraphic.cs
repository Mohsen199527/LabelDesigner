using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        SelectMode SelectMode { get; set; }


        event EventHandler ItemSelected;
        event EventHandler ItemDeselected;
        event EventHandler<Anchor> CursorChangeRequested;
        abstract IGraphic GetInstance(PointF point);
        IGraphic BindEvent(EventHandler<PointF> handler) {return this;}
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

    public enum SelectMode
    {
        Single = 1,
        Grouping = 2,
    }

}
