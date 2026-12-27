using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class Fibonacci : IProblem
    {
        public string Name
        {
            get
            {
                return "Fibonacci";
            }
        }

        public void Run()
        {
            int n = 0;
            Console.WriteLine("{0}: {1}", n, Fib(n));
            n = 10;
            Console.WriteLine("{0}: {1}", n, Fib(n));
            n = 35;
            Console.WriteLine("{0}: {1}", n, Fib(n));
        }

        // Simpliest method is recursive, but slow
        // Efficient method is dynamic programming, remember last two values, compute in linear time
        internal int Fib(int n)
        {
            int pprev = 0;
            int prev = 1;
            if (n == 0)
            {
                return 0;
            }
            else
            {
                while (n > 1)
                {
                    int sum = pprev + prev;
                    pprev = prev;
                    prev = sum;
                    --n;
                }
            }
            return prev;
        }

        internal int FibRecurse(int n)
        {
            if (n == 0) {
                return 0;
            } else if (n == 1) {
                return 1;
            } else {
                return FibRecurse(n - 1) + FibRecurse(n - 2);
            }
        }
    }
}
