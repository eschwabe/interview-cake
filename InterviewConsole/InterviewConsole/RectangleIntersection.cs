using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class RectangleIntersection : IProblem
    {
        public string Name
        {
            get
            {
                return "RectangleIntersection";
            }
        }

        public void Run()
        {
            PrintIntersection(new Rectangle(0, 0, 10, 20), new Rectangle(5, 5, 10, 20));
            PrintIntersection(new Rectangle(0, 0, 10, 20), new Rectangle(20, 20, 10, 20));
            PrintIntersection(new Rectangle(0, 0, 10, 20), new Rectangle(5, 5, 1, 1));
        }

        private void PrintIntersection(Rectangle r1, Rectangle r2)
        {
            Console.WriteLine("Rect1: " + r1);
            Console.WriteLine("Rect2: " + r2);
            Console.WriteLine("Inter: " + ComputeIntersection(r1, r2));
        }

        internal Rectangle ComputeIntersection(Rectangle r1, Rectangle r2)
        {
            int leftX = Math.Max(r1.leftX, r2.leftX);
            int rightX = Math.Min(r1.rightX, r2.rightX);
            int bottomY = Math.Max(r1.bottomY, r2.bottomY);
            int topY = Math.Min(r1.topY, r2.topY);

            if (rightX <= leftX || topY <= bottomY)
            {
                return new Rectangle();
            }

            return new Rectangle(
                leftX,
                bottomY,
                rightX - leftX,
                topY - bottomY);
        }

        public class Rectangle
        {
            // coordinates of bottom left corner
            public int leftX;
            public int bottomY;

            // dimensions
            public int width;
            public int height;

            public int rightX
            {
                get
                {
                    return leftX + width;
                }
            }

            public int topY
            {
                get
                {
                    return bottomY + height;
                }
            }

            public Rectangle()
            {
                this.leftX = 0;
                this.bottomY = 0;
                this.width = 0;
                this.height = 0;
            }

            public Rectangle(int leftX, int bottomY, int width, int height)
            {
                this.leftX = leftX;
                this.bottomY = bottomY;
                this.width = width;
                this.height = height;
            }

            public override string ToString()
            {
                return string.Format("X: {0}, Y: {1}, W: {2}, H: {3}", leftX, bottomY, width, height);
            }
        }
    }
}
