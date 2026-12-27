using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class CakeThief : IProblem
    {
        public string Name
        {
            get
            {
                return "CakeThief";
            }
        }

        public void Run()
        {
            CakeType[] cakeTypes = new CakeType[] {
                new CakeType(7, 160),
                new CakeType(3, 90),
                new CakeType(2, 15),
            };

            int capacity = 20;

            Console.WriteLine("MaxCapacity: {0}, MaxValue: {1}", capacity, FindMaxDuffelBagValue(capacity, cakeTypes));
        }

        internal int FindMaxDuffelBagValue(int maxCapacity, CakeType[] cakeTypes)
        {
            return FindMaxDuffelBagValue(maxCapacity, cakeTypes, 0, 0, 0);
        }

        private int FindMaxDuffelBagValue(int maxCapacity, CakeType[] cakeTypes, int cakeTypePos, int currentCapacity, int currentValue)
        {
            if (cakeTypePos >= cakeTypes.Length)
            {
                return currentValue;
            }

            // take no more of this type
            int maxValue = FindMaxDuffelBagValue(maxCapacity, cakeTypes, cakeTypePos + 1, currentCapacity, currentValue);

            // or take one more, if it fits
            int newWeight = currentCapacity + cakeTypes[cakeTypePos].weight;
            int newValue = currentValue + cakeTypes[cakeTypePos].value;
            if (newWeight <= maxCapacity)
            {
                maxValue = Math.Max(maxValue, FindMaxDuffelBagValue(maxCapacity, cakeTypes, cakeTypePos, newWeight, newValue));
            }

            return maxValue;
        }

        internal class CakeType
        {

            public int weight;
            public int value;

            public CakeType(int weight, int value)
            {
                this.weight = weight;
                this.value = value;
            }

        }
    }
}
