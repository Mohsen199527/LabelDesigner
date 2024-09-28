using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Entities
{
    public interface IHandles
    {
        IList<Handle> Handles { get; set; }
        void DrawHandles(Graphics g);
        void DrawRectangleAroundLine(Graphics g);
    }
}
