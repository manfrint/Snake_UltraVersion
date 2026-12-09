using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Snake.GameLogic;
using System.Drawing;

namespace Snake.Objects
{
    internal class Apples
    {
        public Point Position {  get;private set; }

        private Random random;

        public Apples(int widht, int height, List<Point> rocks)
        {
            random = new Random();
            NewGeneration (widht, height, rocks);
        }

        public void NewGeneration(int widht, int height, List<Point> rocks)
        {
            do
            {
                Position = new Point(random.Next(0, widht),random.Next(0,height));

            }
            while (rocks.Contains(Position));
        }
    }
}
