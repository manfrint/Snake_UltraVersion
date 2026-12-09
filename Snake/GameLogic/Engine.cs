using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Snake.Objects;
using System.Drawing;
using System.Windows.Forms;

namespace Snake.GameLogic
{
    public class Engine 
    {
        public Snake1 Snake { get; private set; }

        public Apples Apples{ get; private set; }

        public HashSet<Point> Rocks { get; private set; } = new HashSet<Point>();

        public int Score { get; private set; }

        private int width;
        private int height;

        public Engine(int  width, int height,int numberOfRocks)
        {
            this.width = width;
            this.height = height;
            Snake = new Snake1(5,5,width,height);
            Apples = new Apples(width,height,Rocks.ToList());

        }

        private void RockGenerator (int numberOfRocks)
        {
            Random random = new Random();
            Rocks.Clear();

            for (int i = 0; i < numberOfRocks; i++)
            {
                Point rock;
                do
                {
                    rock = new Point(random.Next(0, width),random.Next(0,height));
                }
                while (Rocks.Contains(rock)|| Rocks.Equals(Apples.Position));

                Rocks.Add(rock);
            }
        }

        public bool GameProcess()
        {
            bool grow = Snake.Body[0] == Apples.Position;
            if (grow)
            {
                Score++;
                Apples.AppleGeneration(width, height,Rocks.ToList());
            }
            if (Snake.SelfCollision() || Snake.WallCollision() || Rocks.Contains(Snake.Body[0]))
            {
                return false;
            }
            return true;
        }

        public void Reset(int numberOfRocks)
        {
            Score = 0;
            Snake = new Snake1(5, 5, width, height);
            RockGenerator(numberOfRocks);
            Apples.AppleGeneration(width,height,Rocks.ToList());
        }




    }
}
