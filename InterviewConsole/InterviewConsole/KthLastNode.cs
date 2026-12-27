using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class KthLastNode : IProblem
    {
        internal class LinkedListNode
        {
            public String value;
            public LinkedListNode next;

            public LinkedListNode(String value)
            {
                this.value = value;
            }

            public override string ToString()
            {
                return value;
            }
        }

        public string Name
        {
            get
            {
                return "KthLastNode";
            }
        }

        public void Run()
        {
            LinkedListNode a = new LinkedListNode("Angel Food");
            LinkedListNode b = new LinkedListNode("Bundt");
            LinkedListNode c = new LinkedListNode("Cheese");
            LinkedListNode d = new LinkedListNode("Devil's Food");
            LinkedListNode e = new LinkedListNode("Eccles");
            a.next = b;
            b.next = c;
            c.next = d;
            d.next = e;

            int k = 2;
            Console.WriteLine("K={0}, Node={1}", k, KthToLastNode(a, k));
            k = 7;
            Console.WriteLine("K={0}, Node={1}", k, KthToLastNode(a, k));
            k = 3;
            Console.WriteLine("K={0}, Node={1}", k, KthToLastNode(a, k));
        }

        // K=1 is the last node. Null if the list has fewer than k nodes.
        internal LinkedListNode KthToLastNode(LinkedListNode head, int k)
        {
            if (k < 1)
            {
                return null;
            }

            int count = 1;
            LinkedListNode node = head;
            while (count < k && node != null)
            {
                node = node.next;
                count++;
            }
            if (node == null)
            {
                return null;
            }

            LinkedListNode kthNode = head;
            while (node.next != null)
            {
                node = node.next;
                kthNode = kthNode.next;
            }
            return kthNode;
        }
    }
}
