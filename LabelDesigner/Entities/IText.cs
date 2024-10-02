using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Entities
{
    public interface IText
    {
        string? Text { get; set; }
        bool IsSingleLine { get; }
        LineModes LineMode { get; set; }
        float FontSize { get; set; }
        string FontFamily { get; set; }
        bool Bold { get; set; }
        bool UnderLine { get; set; }
        bool Italic { get; set; }
        Color Color { get; set; }
        StringAlignment StringAlignment { get; set; }
        bool IsDoubleClickOn(PointF point);
        void UpdateSize();

    }
    public enum LineModes
    {
        SingleLine = 1,
        MultiLine = 2,
    }


}
