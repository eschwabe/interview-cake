using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InterviewConsole.Tests
{
    [TestClass]
    public class StackAndQueueTests
    {
        [TestMethod]
        public void MaxStackTracksMaxThroughPushesAndPops()
        {
            var stack = new MaxStackProblem.MaxStack<int>();
            int[] items = { 3, 1, 8, 5, 8, 9 };
            int[] maxValues = { 3, 3, 8, 8, 8, 9 };

            for (int i = 0; i < items.Length; ++i)
            {
                stack.Push(items[i]);
                Assert.AreEqual(maxValues[i], stack.Max());
            }
            for (int i = items.Length - 1; i >= 0; --i)
            {
                Assert.AreEqual(maxValues[i], stack.Max());
                Assert.AreEqual(items[i], stack.Pop());
            }
            Assert.ThrowsExactly<InvalidOperationException>(() => stack.Pop());
        }

        [TestMethod]
        public void MaxStackUsesItsOwnMax()
        {
            // Max() without a tracked value has to fail, not fall back to LINQ's Max()
            var stack = new MaxStackProblem.MaxStack<string>();
            Assert.ThrowsExactly<InvalidOperationException>(() => stack.Max());
        }

        [TestMethod]
        public void QueueKeepsOrderWhenCallsAreMixed()
        {
            var queue = new QueueTwoStacks.QueueWithStacks<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            Assert.AreEqual(1, queue.Dequeue());
            queue.Enqueue(3);
            Assert.AreEqual(2, queue.Dequeue());
            Assert.AreEqual(3, queue.Dequeue());
            Assert.ThrowsExactly<InvalidOperationException>(() => queue.Dequeue());
        }

        [TestMethod]
        [DataRow("(([[]]{{}}))", true)]
        [DataRow("", true)]
        [DataRow("a(b)c", true)]
        [DataRow("([[]]{{}}))", false)]
        [DataRow("(([{{}}))", false)]
        [DataRow("([)]", false)]
        [DataRow("(", false)]
        public void BracketValidatorMatchesPairs(string text, bool expected)
        {
            Assert.AreEqual(expected, new BracketValidator().Validate(text));
        }
    }
}
