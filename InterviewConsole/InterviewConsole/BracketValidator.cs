using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class BracketValidator : IProblem
    {
        public string Name
        {
            get
            {
                return "BracketValidator";
            }
        }

        public void Run()
        {
            string test = "(([[]]{{}}))";
            Console.WriteLine("{0}: {1}", test, Validate(test));
            test = "([[]]{{}}))";
            Console.WriteLine("{0}: {1}", test, Validate(test));
            test = "(([{{}}))";
            Console.WriteLine("{0}: {1}", test, Validate(test));
        }

        internal bool Validate(string s)
        {
            Stack<char> bracketOpen = new Stack<char>();
            Dictionary<char, char> bracketMapping = new Dictionary<char, char>
            {
                { '[', ']' },
                { '{', '}' },
                { '(', ')' },
            };

            foreach (var c in s)
            {
                if (bracketMapping.Keys.Contains(c))
                {
                    bracketOpen.Push(c);
                }
                else if (bracketMapping.Values.Contains(c))
                {
                    if (bracketOpen.Count == 0 || bracketMapping[bracketOpen.Pop()] != c)
                    {
                        return false;
                    }
                }
            }
            if (bracketOpen.Count != 0)
            {
                return false;
            }
            return true;
        }
    }
}
