using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.GameLogic;
using System.Drawing;


namespace Snake.Objects
{
    public class Snake1
    {
        public List<Point> Body { get; set; }
        public Movement Movement { get; set; }
         
        private int width;

        private int height;

        public Snake1(int StartX, int StartY, int height,int widht)
        {
            Body = new List<Point> { new Point(StartX, StartY) };
            Movement = new Movement();
            this.width = widht; 
            this.height = height;
        }
        public void Move(bool grow, bool wrap)
        {
            Movement.Update();
            Point newHead = Movement.GetNextPosition(Body[0]);

            if (wrap)
            {
                newHead = new Point(
                    ((newHead.X % width) + width) % width,
                    ((newHead.Y % height) + height) % height);
            }
            Body.Insert(0, newHead);
            if (!grow)
            {
                Body.RemoveAt(Body.Count - 1);
            }    
        }

        public bool SelfCollision()
        {
            Point head = Body[0];
            for (int i = 1; i < Body.Count; i++)
            {
                if (Body[i] == head)
                {
                    return true;
                }
            }
            return false;
        }

        public bool WallCollision()
        {
            Point head = Body[0];
            return head.X < 0 || head.X >= width || head.Y < 0 || head.Y >= height;
        }

        public void Shrink(int cells)
        {
            int remove = Math.Min(cells, Math.Max(0, Body.Count - 2));
            for (int i = 0; i < remove; i++)
                Body.RemoveAt(Body.Count - 1);
        }
    }
}
