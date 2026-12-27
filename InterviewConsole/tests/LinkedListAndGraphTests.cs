using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InterviewConsole.Tests
{
    [TestClass]
    public class LinkedListAndGraphTests
    {
        [TestMethod]
        [DataRow(1, "c")]
        [DataRow(2, "b")]
        [DataRow(3, "a")]
        [DataRow(4, null)]
        [DataRow(0, null)]
        public void KthLastNodeCountsFromTheEnd(int k, string expected)
        {
            var head = new KthLastNode.LinkedListNode("a")
            {
                next = new KthLastNode.LinkedListNode("b") { next = new KthLastNode.LinkedListNode("c") }
            };
            Assert.AreEqual(expected, new KthLastNode().KthToLastNode(head, k)?.value);
        }

        [TestMethod]
        public void DeleteNodeRemovesNodeFromMiddle()
        {
            var c = new DeleteNode.LinkedListNode("C");
            var b = new DeleteNode.LinkedListNode("B", c);
            var a = new DeleteNode.LinkedListNode("A", b);

            new DeleteNode().Delete(b);

            Assert.AreEqual("C", a.next.value);
            Assert.IsNull(a.next.next);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        public void ReverseLinkedListReversesOrder(int length)
        {
            ReverseLinkedList.Node head = null;
            for (int value = length; value > 0; --value)
            {
                head = new ReverseLinkedList.Node { value = value, next = head };
            }

            var reversed = new List<int>();
            for (var node = new ReverseLinkedList().ReverseList(head); node != null; node = node.next)
            {
                reversed.Add(node.value);
            }
            CollectionAssert.AreEqual(Enumerable.Range(1, length).Reverse().ToList(), reversed);
        }

        [TestMethod]
        public void GraphColoringGivesNeighborsDifferentColors()
        {
            // A ring of five with a chord, and a separate pair
            var graph = Enumerable.Range(0, 7).Select(i => new GraphNode(i.ToString())).ToList();
            int[,] edges = { { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 4 }, { 4, 0 }, { 0, 2 }, { 5, 6 } };
            for (int i = 0; i < edges.GetLength(0); ++i)
            {
                graph[edges[i, 0]].AddNeighbor(graph[edges[i, 1]]);
                graph[edges[i, 1]].AddNeighbor(graph[edges[i, 0]]);
            }

            new GraphColoring().ColorGraph(graph);

            foreach (var node in graph)
            {
                Assert.IsNotNull(node.Color, node.Label);
                foreach (var neighbor in node.Neighbors)
                {
                    Assert.AreNotEqual(node.Color, neighbor.Color);
                }
            }
            // No node has more than three neighbors, so four colors are always enough
            Assert.IsLessThanOrEqualTo(4, graph.Select(n => n.Color).Distinct().Count());
        }
    }
}
