using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Kernels
{
    public interface IKernel
    {
        IKernel Initialize();
        IKernel Start();
        IKernel Stop();
        IKernel Execution(object e);
    }
}
