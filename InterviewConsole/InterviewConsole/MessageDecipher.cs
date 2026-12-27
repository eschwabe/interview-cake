using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class MessageDecipher : IProblem
    {
        public string Name
        {
            get
            {
                return "MessageDecipher";
            }
        }

        public void Run()
        {
            var s = new StringBuilder("Testing new sentence and stuff");
            Console.WriteLine("Original: {0}", s.ToString());
            Decipher(s);
            Console.WriteLine("Decipher: {0}", s.ToString());
        }

        internal void Decipher(StringBuilder s)
        {
            Rotate(s, 0, s.Length - 1);

            int start = 0;
            while (start < s.Length)
            {
                int end = FindWhitespacePosition(s, start);
                Rotate(s, start, end - 1);
                start = end + 1;
            }
        }

        private void Rotate(StringBuilder s, int start, int end)
        {
            while (end > start)
            {
                char tmp = s[start];
                s[start] = s[end];
                s[end] = tmp;
                ++start;
                --end;
            }
        }

        private int FindWhitespacePosition(StringBuilder s, int start)
        {
            int index = start;
            while (index < s.Length && s[index] != ' ')
            {
                ++index;
            }
            return index;
        }
    }
}
