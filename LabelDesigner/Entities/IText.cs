using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Entities
{
    public interface IText : ISettingFont , ITextField
    {
        bool IsSingleLine { get; }
        LineModes LineMode { get; set; }
        void UpdateSize();


    }
    public enum LineModes
    {
        SingleLine = 1,
        MultiLine = 2,
    }

    public interface ITextField
    {
        string? Text { get; set; }
        bool IsDoubleClickOn(PointF point);
        public event EventHandler<PointF>? TextChangeEventHandler;
    }

}
