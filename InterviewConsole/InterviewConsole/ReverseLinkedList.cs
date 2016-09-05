using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class ReverseLinkedList : IProblem
    {
        public class Node
        {
            public int value;
            public Node next;
        }

        public string Name
        {
            get
            {
                return "ReverseLinkedList";
            }
        }

        private Node GenerateList()
        {
            Node head = new Node();
            head.value = 0;
            Node cur = head;
            for (int i = 1; i < 10; ++i)
            {
                cur.next = new Node();
                cur.next.value = i;
                cur = cur.next;
            }
            return head;
        }

        public void PrintList(Node head)
        {
            while (head != null)
            {
                Console.Write(head.value);
                Console.Write(" ");
                head = head.next;
            }
            Console.WriteLine();
        }

        public void Run()
        {
            Node head = GenerateList();
            PrintList(head);
            head = ReverseList(head);
            PrintList(head);
        }

        public Node ReverseList(Node head)
        {
            
            if (head == null || head.next == null)
            {
                return head;
            }
            Node prev = head;
            Node current = head.next;
            head.next = null;
            while (current != null)
            {
                Node next = current.next;
                current.next = prev;
                prev = current;
                current = next;
            }
            return prev;
        }
    }
}
