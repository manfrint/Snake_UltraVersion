using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Snake.GameLogic;

namespace Snake.Objects
{
    public class Food
    {
        public Point Position { get; private set; }
        public FoodType Type { get; private set; }

        private readonly FoodSpawnProbability probability;
        private readonly Random random;

        public Food(FoodSpawnProbability probability, Random random)
        {
            this.probability = probability;
            this.random = random;
        }

        public void FoodSpawn(int width, int height, HashSet<Point> occupied, HashSet<Point> rocks, bool wallsKill)
        {
            int maxAttempts = width * height * 10;
            int attempts = 0;
            bool valid = false;

            do
            {
                Position = new Point(random.Next(0, width), random.Next(0, height));
                attempts++;

                if (attempts > maxAttempts) break;
                if (occupied.Contains(Position)) continue;

                int blockedNeighbors = 0;

                Point[] neighbors = {
                    new Point(Position.X, Position.Y - 1),
                    new Point(Position.X, Position.Y + 1),
                    new Point(Position.X - 1, Position.Y),
                    new Point(Position.X + 1, Position.Y)
                };

                foreach (var n in neighbors)
                {
                    if (rocks.Contains(n)) blockedNeighbors++;
                    else if (wallsKill && (n.X < 0 || n.X >= width || n.Y < 0 || n.Y >= height)) blockedNeighbors++;
                }

                if (blockedNeighbors >= 3) continue;

                valid = true;
            }
            while (!valid);

            Type = probability.Roll(random);
        }
    }
}
