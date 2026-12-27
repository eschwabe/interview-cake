using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class QueueTwoStacks : IProblem
    {
        public string Name
        {
            get
            {
                return "QueueTwoStacks";
            }
        }

        public void Run()
        {
            QueueWithStacks<int> queue = new QueueWithStacks<int>();

            int tmp = 1;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);
            tmp = 2;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);
            tmp = 3;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);
            tmp = 4;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);

            Console.WriteLine("Dequeue={0}", queue.Dequeue());
            Console.WriteLine("Dequeue={0}", queue.Dequeue());
            Console.WriteLine("Dequeue={0}", queue.Dequeue());

            tmp = 5;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);
            tmp = 6;
            queue.Enqueue(tmp);
            Console.WriteLine("Enqueue={0}", tmp);

            Console.WriteLine("Dequeue={0}", queue.Dequeue());
            Console.WriteLine("Dequeue={0}", queue.Dequeue());
            Console.WriteLine("Dequeue={0}", queue.Dequeue());
        }

        internal class QueueWithStacks<T>
        {
            private Stack<T> input = new Stack<T>();
            private Stack<T> output = new Stack<T>();

            public void Enqueue(T item)
            {
                input.Push(item);
            }

            public T Dequeue()
            {
                if (output.Count == 0)
                {
                    while (input.Count > 0)
                    {
                        output.Push(input.Pop());
                    }
                }
                return output.Pop();
            }
        }
    }
}
