using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    public class GraphNode
    {
        public string Label { get; }
        public ISet<GraphNode> Neighbors { get; }
        public string Color { get; set; }

        public GraphNode(string label)
        {
            Label = label;
            Neighbors = new HashSet<GraphNode>();
        }

        public void AddNeighbor(GraphNode neighbor)
        {
            Neighbors.Add(neighbor);
        }

        public void Print()
        {
            StringBuilder neighbors = new StringBuilder();
            foreach (var n in this.Neighbors)
            {
                neighbors.Append(n.Label + ", ");
            }

            Console.WriteLine("[{0}] Color: {1} Neighbors: {2}", this.Label, this.Color, neighbors);
        }
    }

    class GraphColoring : IProblem
    {
        public string Name
        {
            get
            {
                return "GraphColoring";
            }
        }

        public void Run()
        {
            var a = new GraphNode("a");
            var b = new GraphNode("b");
            var c = new GraphNode("c");
            var d = new GraphNode("d");

            a.AddNeighbor(b);
            a.AddNeighbor(c);
            a.AddNeighbor(d);
            b.AddNeighbor(a);
            b.AddNeighbor(c);
            c.AddNeighbor(b);
            c.AddNeighbor(a);
            d.AddNeighbor(a);

            var graph = new List<GraphNode>
            {
                a,
                b,
                c,
                d
            };

            ColorGraph(graph);

            foreach (var n in graph)
            {
                n.Print();
            }
        }

        internal void ColorGraph(List<GraphNode> graph)
        {
            var colors = new List<String>();
            for (int i = 0; i <= graph.Count; ++i)
            {
                colors.Add(i.ToString());
            }

            var visitedNodes = new Dictionary<GraphNode, bool>();
            foreach (var n in graph)
            {
                visitedNodes.Add(n, false);
            }

            // start from every node, in case the graph isn't connected
            foreach (var n in graph)
            {
                ColorNode(n, visitedNodes, colors);
            }
        }

        public void ColorNode(GraphNode node, Dictionary<GraphNode, bool> visitedNodes, List<String> colors)
        {
            if (visitedNodes[node])
            {
                return;
            }

            // check assigned adjacent nodes for colors
            HashSet<String> adjacentColors = new HashSet<String>();
            foreach (var adjNode in node.Neighbors)
            {
                if (visitedNodes[adjNode])
                {
                    adjacentColors.Add(adjNode.Color);
                }
            }

            // find unused color in list
            int colorIndex = 0;
            while (colorIndex < colors.Count && adjacentColors.Contains(colors[colorIndex]))
            {
                ++colorIndex;
            }

            // assign color and mark visited
            node.Color = colors[colorIndex];
            visitedNodes[node] = true;

            // continue to adjacent nodes
            foreach (var adjNode in node.Neighbors)
            {
                ColorNode(adjNode, visitedNodes, colors);
            }
        }
    }
}
