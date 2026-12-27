using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class FindDuplicate: IProblem
    {
        public string Name
        {
            get
            {
                return "Find Duplicate";
            }
        }

        public void Run()
        {
            int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 0, 1, 2, 3 };
            int? duplicate = Find(input);
            if (duplicate.HasValue)
            {
                Console.WriteLine("Found duplicate: " + duplicate);
            }
        }

        // Smallest number that appears more than once, or null. Sorts the input.
        internal int? Find(int[] input)
        {
            Array.Sort(input);

            for (int i = 1; i < input.Length; ++i)
            {
                if(input[i-1] == input[i])
                {
                    return input[i];
                }
            }
            return null;
        }
    }
}
