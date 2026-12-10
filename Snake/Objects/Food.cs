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

        public void FoodSpawn(int width, int height, HashSet<Point> occupied)
        {
            int maxAttempts = width * height * 2;
            int attempts = 0;   
            do
            {
                Position = new Point(random.Next(0, width), random.Next(0, height));
                attempts++;
            }
            while (occupied.Contains(Position) && attempts < maxAttempts);

            Type = probability.Roll(random);
        }
    }
}
