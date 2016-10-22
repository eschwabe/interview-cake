using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class DeleteNode : IProblem
    {
        public string Name
        {
            get
            {
                return "DeleteNode";
            }
        }

        public void Run()
        {
            LinkedListNode d = new LinkedListNode("D");
            LinkedListNode c = new LinkedListNode("C", d);
            LinkedListNode b = new LinkedListNode("B", c);
            LinkedListNode a = new LinkedListNode("A", b);
            Print(a);
            Delete(b);
            Print(a);
        }

        public void Delete(LinkedListNode node)
        {
            if (node.next != null)
            {
                node.value = node.next.value;
                node.next = node.next.next;
            }
        }

        private void Print(LinkedListNode node)
        {
            LinkedListNode current = node;
            while (current != null)
            {
                Console.Write(current.value + " -> ");
                current = current.next;
            }
            Console.WriteLine();
        }

        public class LinkedListNode
        {
            public string value;
            public LinkedListNode next;

            public LinkedListNode(string value, LinkedListNode next = null)
            {
                this.value = value;
                this.next = next;
            }
        }

    }
}
