using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    public interface IProblem
    {
        string Name { get; }

        void Run();
    }
}
