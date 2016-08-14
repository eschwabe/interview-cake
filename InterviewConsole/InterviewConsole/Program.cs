using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            IProblem[] problems =
            {
                new FindDuplicate()
            };

            foreach(var p in problems)
            {
                p.Run();
            }
            Console.ReadLine();
        }
    }
}
