using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class FindRotation : IProblem
    {
        public string Name
        {
            get
            {
                return "FindRotation";
            }
        }

        public void Run()
        {
            string[] words1 =
            {
                "ptolemaic",
                "retrograde",
                "supplant",
                "undulate",
                "xenoepist",
                "asymptote", // start
                "babka",
                "banoffee",
                "engender",
                "karpatka",
                "othellolagkage"
            };

            string[] words2 =
            {
                "asymptote", // start
                "babka",
                "banoffee",
                "engender",
                "karpatka",
                "othellolagkage",
                "ptolemaic",
                "retrograde",
                "supplant",
                "undulate",
                "xenoepist"
            };

            Console.WriteLine("Found: " + Find(words1, 0, words1.Length - 1));
            Console.WriteLine("Found: " + Find(words2, 0, words2.Length - 1));
        }

        private int Find(string[] words, int start, int end)
        {
            if (start == end)
            {
                return 0;
            }

            int mid = start + (end - start) / 2;

            if (mid > 0 && words[mid].CompareTo(words[mid-1]) < 0)
            {
                return mid;
            }

            if (words[mid].CompareTo(words[start]) < 0)
            {
                return Find(words, start, mid-1);
            }
            else
            {
                return Find(words, mid+1, end);
            }
        }
    }
}
