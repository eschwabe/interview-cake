using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class TwoEgg : IProblem
    {
        public string Name
        {
            get
            {
                return "TwoEgg";
            }
        }

        public void Run()
        {
            int maxFloor = 100;
            int safeFloor = 10;
            Console.WriteLine("Max: {0}, Safe: {1}, Steps: {2}", maxFloor, safeFloor, RunTest(maxFloor, new EggTest(safeFloor - 1)));
            safeFloor = 33;
            Console.WriteLine("Max: {0}, Safe: {1}, Steps: {2}", maxFloor, safeFloor, RunTest(maxFloor, new EggTest(safeFloor - 1)));
            safeFloor = 67;
            Console.WriteLine("Max: {0}, Safe: {1}, Steps: {2}", maxFloor, safeFloor, RunTest(maxFloor, new EggTest(safeFloor - 1)));
            safeFloor = 99;
            Console.WriteLine("Max: {0}, Safe: {1}, Steps: {2}", maxFloor, safeFloor, RunTest(maxFloor, new EggTest(safeFloor - 1)));
        }

        internal int RunTest(int maxFloor, EggTest checker)
        {
            int stepCount = 0;
            //int stepSize = Convert.ToInt32(Math.Sqrt(Convert.ToDouble(maxFloor)));
            int stepSize = 14;
            int floor = 0;
            for (floor = stepSize; floor < maxFloor && stepSize > 0; floor += stepSize)
            {
                if (checker.TestFloor(floor))
                {
                    break;
                }
                --stepSize;
                ++stepCount;
            }
            for (floor -= stepSize; floor <= maxFloor; ++floor)
            {
                if (checker.TestFloor(floor))
                {
                    break;
                }
                ++stepCount;
            }
            return stepCount;
        }

        internal class EggTest
        {
            private int mSafeFloor;
            public EggTest(int safeFloor)
            {
                this.mSafeFloor = safeFloor;
            }

            public bool TestFloor(int floor)
            {
                return floor > this.mSafeFloor;
            }
        }

    }
}
