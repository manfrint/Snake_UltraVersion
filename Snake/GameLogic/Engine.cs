using Snake.Objects;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Snake.GameLogic
{
    public class Engine
    {
        public Snake1 Snake { get; private set; }
        public Apples Apples { get; private set; }
        public HashSet<Point> Rocks { get; private set; } = new HashSet<Point>();
        public int Score { get; private set; }

        private int width;
        private int height;
        private static readonly Random rng = new Random();

        public Engine(int width, int height, int numberOfRocks)
        {
            this.width = width;
            this.height = height;

            Rocks.Clear();
            RockGenerator(numberOfRocks);

            Snake = new Snake1(5, 5, height, width);
            Apples = new Apples(width, height, Rocks.ToList());
        }

        private void RockGenerator(int numberOfRocks)
        {
            int maxFree = width * height - 1;
            int count = Math.Min(numberOfRocks, maxFree);

            for (int i = 0; i < count; i++)
            {
                Point rock;
                do
                {
                    rock = new Point(rng.Next(0, width), rng.Next(0, height));
                }
                while (Rocks.Contains(rock) || rock == new Point(5, 5));
                Rocks.Add(rock);
            }
        }

        public bool Tick()
        {
            bool grow = Snake.Body[0] == Apples.Position;

            Snake.Move(grow);

            if (grow)
            {
                Score++;
                Apples.AppleGeneration(width, height, Rocks.ToList());
            }

            if (Snake.SelfCollision() || Snake.WallCollision() || Rocks.Contains(Snake.Body[0]))
                return false;

            return true;
        }
    }
}
