using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InterviewConsole.Tests
{
    [TestClass]
    public class MathTests
    {
        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(2, 1)]
        [DataRow(10, 55)]
        [DataRow(20, 6765)]
        public void FibonacciMethodsAgree(int n, int expected)
        {
            Assert.AreEqual(expected, new Fibonacci().Fib(n));
            Assert.AreEqual(expected, new Fibonacci().FibRecurse(n));
        }

        [TestMethod]
        public void CakeThiefFindsBestValue()
        {
            var problem = new CakeThief();
            var small = new CakeThief.CakeType(2, 15);
            CakeThief.CakeType[] cakes = { new CakeThief.CakeType(7, 160), new CakeThief.CakeType(3, 90), small };
            Assert.AreEqual(555, problem.FindMaxDuffelBagValue(20, cakes));
            Assert.AreEqual(0, problem.FindMaxDuffelBagValue(1, cakes));

            // The best choice skips the type in the middle
            CakeThief.CakeType[] skip = { new CakeThief.CakeType(10, 100), new CakeThief.CakeType(5, 1), small };
            Assert.AreEqual(115, problem.FindMaxDuffelBagValue(12, skip));

            // The first type doesn't fit at all
            CakeThief.CakeType[] tooHeavy = { new CakeThief.CakeType(50, 900), small };
            Assert.AreEqual(30, problem.FindMaxDuffelBagValue(5, tooHeavy));
        }

        [TestMethod]
        public void RectangleIntersectionFindsOverlap()
        {
            AssertIntersection("X: 5, Y: 5, W: 5, H: 15", new[] { 0, 0, 10, 20 }, new[] { 5, 5, 10, 20 });
            // One inside the other
            AssertIntersection("X: 5, Y: 6, W: 1, H: 2", new[] { 0, 0, 10, 20 }, new[] { 5, 6, 1, 2 });
            // Apart, then only touching
            AssertIntersection("X: 0, Y: 0, W: 0, H: 0", new[] { 0, 0, 10, 20 }, new[] { 20, 20, 10, 20 });
            AssertIntersection("X: 0, Y: 0, W: 0, H: 0", new[] { 0, 0, 10, 20 }, new[] { 10, 0, 10, 20 });
        }

        private static void AssertIntersection(string expected, int[] first, int[] second)
        {
            var problem = new RectangleIntersection();
            var r1 = new RectangleIntersection.Rectangle(first[0], first[1], first[2], first[3]);
            var r2 = new RectangleIntersection.Rectangle(second[0], second[1], second[2], second[3]);
            Assert.AreEqual(expected, problem.ComputeIntersection(r1, r2).ToString());
            Assert.AreEqual(expected, problem.ComputeIntersection(r2, r1).ToString());
        }

        [TestMethod]
        public void TwoEggNeverNeedsMoreThan14Steps()
        {
            int most = 0;
            for (int safeFloor = 0; safeFloor <= 100; ++safeFloor)
            {
                most = Math.Max(most, new TwoEgg().RunTest(100, new TwoEgg.EggTest(safeFloor)));
            }
            Assert.AreEqual(14, most);
        }
    }
}
