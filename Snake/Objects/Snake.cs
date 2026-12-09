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
        public void Move (bool grow)
        {
            Movement.Update();
            Point newHead = Movement.GetNextPosition(Body[0]);
            Body.Insert(0, newHead);

            if (!grow)
            {
                Body.RemoveAt(Body.Count -1);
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
            for (int i = 1;i < Body.Count; i++)
            {
                if (head.X < 0 || head.X >=width || head.Y < 0 || head.Y>= height)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
