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

        private int FindMaxDuffelBagValue(int maxCapacity, CakeType[] cakeTypes)
        {
            int maxValue = 0;
            for (var pos = 0; pos < cakeTypes.Length; ++pos)
            {
                maxValue = Math.Max(maxValue, FindMaxDuffelBagValue(maxCapacity, cakeTypes, pos, 0, 0));
            }
            return maxValue;
        }

        private int FindMaxDuffelBagValue(int maxCapacity, CakeType[] cakeTypes, int cakeTypePos, int currentCapacity, int currentValue)
        {
            if (cakeTypePos >= cakeTypes.Length)
            {
                return currentValue;
            }

            int newWeight = currentCapacity + cakeTypes[cakeTypePos].weight;
            int newValue = currentValue + cakeTypes[cakeTypePos].value;

            if (newWeight > maxCapacity)
            {
                return currentValue;
            }

            return Math.Max(
                FindMaxDuffelBagValue(maxCapacity, cakeTypes, cakeTypePos, newWeight, newValue),
                FindMaxDuffelBagValue(maxCapacity, cakeTypes, cakeTypePos + 1, newWeight, newValue));
        }

        class CakeType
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
