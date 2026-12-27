using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class TwoSum : IProblem
    {
        public string Name
        {
            get
            {
                return "Two Sum";
            }
        }

        public void Run()
        {
            int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 0, 1, 2, 3 };
            int total = 0;

            Tuple<int, int> pair = FindPair(input, total);
            if(pair != null)
            {
                Console.WriteLine("Found Total: {0}, {1}", pair.Item1, pair.Item2);
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }

        // Positions of two numbers that add up to the total, or null
        internal Tuple<int, int> FindPair(int[] input, int total)
        {
            Dictionary<int, int> previous = new Dictionary<int, int>();

            for(int i = 0; i < input.Length; ++i)
            {
                if(previous.ContainsKey(total - input[i]))
                {
                    return Tuple.Create(previous[total - input[i]], i);
                }
                previous[input[i]] = i;
            }
            return null;
        }

        public void RunCached()
        {
            int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 0, 1, 2, 3 };

            Dictionary<int, List<Tuple<int, int>>> sums = new Dictionary<int, List<Tuple<int, int>>>();

            for(int i = 0; i < input.Length; ++i)
            {
                for(int j = i+1; j < input.Length; ++j)
                {
                    int sum = input[i] + input[j];
                    if(!sums.ContainsKey(sum))
                    {
                        sums.Add(sum, new List<Tuple<int, int>>());
                    }
                    sums[sum].Add(new Tuple<int, int>(i, j));
                }
            }

            int total = 2;

            if(sums.ContainsKey(total))
            {
                Console.WriteLine("Found Total: {0}", sums[total][0]);
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }
    }
}
