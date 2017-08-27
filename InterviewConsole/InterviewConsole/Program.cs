using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            IProblem[] problems =
            {
                /*
                new FindDuplicate(),
                new TwoSum(),
                new FindRotation(),
                new ReverseLinkedList(),
                new RectangleIntersection(),
                new WordCloud(),
                new TwoEgg(),
                new Fibonacci(),
                new StolenBreakfastDrone(),
                new CakeThief(),
                new DeleteNode(),
                new KthLastNode(),
                new BracketValidator(),
                new MessageDecipher(),
                new MaxStackProblem(),
                new QueueTwoStacks(),
                */
                new GraphColoring()
            };

            foreach(var p in problems)
            {
                Console.WriteLine("-- " + p.Name + " -- Start --");
                p.Run();
                Console.WriteLine("-- " + p.Name + " -- End --");
            }

            Console.ReadLine();
        }
    }
}
