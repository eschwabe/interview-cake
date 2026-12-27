using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InterviewConsole.Tests
{
    [TestClass]
    public class ArrayAndStringTests
    {
        [TestMethod]
        public void FindRotationFindsEveryRotationPoint()
        {
            string[] sorted = { "ant", "bee", "cat", "dog", "eel", "fox", "gnu" };
            for (int length = 1; length <= sorted.Length; ++length)
            {
                for (int rotation = 0; rotation < length; ++rotation)
                {
                    // Move the last words to the front, so the first word ends up at the rotation point
                    string[] words = sorted.Take(length).ToArray();
                    words = words.Skip(length - rotation).Concat(words.Take(length - rotation)).ToArray();

                    int found = new FindRotation().Find(words, 0, words.Length - 1);
                    Assert.AreEqual(rotation, found, string.Join(" ", words));
                }
            }
        }

        [TestMethod]
        public void FindDuplicateReturnsSmallestDuplicateOrNull()
        {
            var problem = new FindDuplicate();
            Assert.AreEqual(2, problem.Find(new int[] { 5, 2, 9, 5, 2 }));
            Assert.IsNull(problem.Find(new int[] { 3, 1, 2 }));
            Assert.IsNull(problem.Find(new int[0]));
        }

        [TestMethod]
        public void TwoSumFindsPositions()
        {
            var problem = new TwoSum();

            var pair = problem.FindPair(new int[] { 4, 9, -1, 6 }, 5);
            Assert.AreEqual(2, pair.Item1);
            Assert.AreEqual(3, pair.Item2);

            // The same number can be used twice only if it appears twice
            Assert.IsNull(problem.FindPair(new int[] { 5, 1 }, 10));
            Assert.IsNotNull(problem.FindPair(new int[] { 5, 1, 5 }, 10));
        }

        [TestMethod]
        public void StolenBreakfastDroneFindsUnpairedId()
        {
            Assert.AreEqual(7, new StolenBreakfastDrone().FindMissingDuplicate(new List<int> { 4, 7, 12, 4, 12 }));
        }

        [TestMethod]
        [Timeout(5000)]
        [DataRow("one two three", "three two one")]
        [DataRow("single", "single")]
        [DataRow("", "")]
        [DataRow("a  b", "b  a")]
        [DataRow(" lead", "lead ")]
        [DataRow("trail ", " trail")]
        public void MessageDecipherReversesWords(string message, string expected)
        {
            var text = new StringBuilder(message);
            new MessageDecipher().Decipher(text);
            Assert.AreEqual(expected, text.ToString());
        }

        [TestMethod]
        public void WordCloudCountsWordsIgnoringCaseAndPunctuation()
        {
            Dictionary<string, int> words = new WordCloud().CountWords("The cat, the dog.\nTHE end -- a cat!");
            CollectionAssert.AreEquivalent(
                new Dictionary<string, int> { { "the", 3 }, { "cat", 2 }, { "dog", 1 }, { "end", 1 }, { "a", 1 } },
                words);
        }
    }
}
