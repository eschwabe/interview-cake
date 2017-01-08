using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class MaxStackProblem : IProblem
    {
        public string Name
        {
            get
            {
                return "MaxStack";
            }
        }

        public void Run()
        {
            MaxStack<int> stack = new MaxStack<int>();

            stack.Push(1);
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Push(2);
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Push(8);
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Push(5);
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Push(9);
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Pop();
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Pop();
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Pop();
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
            stack.Pop();
            Console.WriteLine("Peek={0}, Max={1}", stack.Peek(), stack.Max());
        }

        private class MaxStack<T> : Stack<T> where T : IComparable
        {
            private Stack<T> mMaxValues = new Stack<T>();

            public new void Push(T item)
            {
                if (mMaxValues.Count == 0 || mMaxValues.Peek().CompareTo(item) >= 0)
                {
                    mMaxValues.Push(item);
                }
                base.Push(item);
            }

            public new T Pop
            {
                get
                {
                    T tmp = base.Pop();
                    if (mMaxValues.Peek().CompareTo(tmp) == 0)
                    {
                        mMaxValues.Pop();
                    }
                    return tmp;
                }
            }

            public T Max
            {
                get
                {
                    return mMaxValues.Peek();
                }
            }
        }
    }
}
