using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class StolenBreakfastDrone : IProblem
    {
        public string Name
        {
            get
            {
                return "StolenBreakfastDrone";
            }
        }

        public void Run()
        {
            int[] ids = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1, 2, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine("Missing Duplicate: {0}", FindMissingDuplicate(ids));
        }

        internal int FindMissingDuplicate(IList<int> ids)
        {
            int missing = 0;
            foreach (var x in ids)
            {
                missing ^= x;
            }
            return missing;
        }
    }
}
