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
        public Food Food { get; private set; }
        public HashSet<Point> Rocks { get; private set; } = new HashSet<Point>();
        public int Score { get; private set; }

        public const int GhostDurationTicks = 20;
        public const int FreezeDurationTicks = 20;
        public const int SpeedBoostDurationTicks = 20;

        private int ghostTicksLeft;
        private int freezeTicksLeft;
        private int speedBoostTicksLeft;

        public bool IsGhost => ghostTicksLeft > 0;
        public bool IsFrozen => freezeTicksLeft > 0;
        public bool IsSpeedBoosted => speedBoostTicksLeft > 0;

        public int GhostTicksLeft => ghostTicksLeft;
        public int FreezeTicksLeft => freezeTicksLeft;
        public int SpeedBoostTicksLeft => speedBoostTicksLeft;

        private int width;
        private int height;
        private readonly Random random = new Random();
        private readonly FoodSpawnProbability foodProbability;

        public Engine(int width, int height, int numberOfRocks, FoodSpawnProbability foodProbability = null,Random random = null)
        {
            this.width = width;
            this.height = height;
            this.random = random ?? new Random();
            this.foodProbability = foodProbability ?? new FoodSpawnProbability();

            Rocks.Clear();
            RockGenerator(numberOfRocks);
            Snake = new Snake1(5, 5, height, width);
            Food = new Food(this.foodProbability, this.random);
            FoodGenerator();
        }

        public double SpeedMultiplier
        {
            get
            {
                double m = 1.0;
                if (IsSpeedBoosted) m *= 0.6;
                if (IsFrozen) m *= 2.0;
                return m;
            }
        }
        private void RockGenerator(int numberOfRocks)
        {
            int maxFree = width * height - 1;
            int count = Math.Min(numberOfRocks, maxFree);
            var reserved = new HashSet<Point> { new Point(5, 5) };

            for (int i = 0; i < count; i++)
            {
                Point rock;
                int attempts = 0;
                do
                {
                    rock = new Point(random.Next(0, width), random.Next(0, height));
                    attempts++;
                    if (attempts > width * height * 2) return;
                }
                while (Rocks.Contains(rock) || reserved.Contains(rock));
                Rocks.Add(rock);
            }
        }
        private void FoodGenerator()
        {
            var occupied = new HashSet<Point>(Rocks);
            foreach (var b in Snake.Body)
            {
                occupied.Add(b);
            }
            Food.FoodSpawn(width, height, occupied);
        }

        public bool Tick()
        {
            bool ateFood = Snake.Body[0] == Food.Position;
            FoodType eatenType = Food.Type;

            bool shouldGrow = ateFood && eatenType != FoodType.Scissors;
            Snake.Move(shouldGrow);

            if (ateFood)
            {
                ApplyFoodEffect(eatenType);
                FoodGenerator();
            }

            bool wallHit = Snake.WallCollision();
            bool selfHit = Snake.SelfCollision();
            bool rockHit = Rocks.Contains(Snake.Body[0]);

            if (IsGhost)
            {
                selfHit = false;
                rockHit = false;
            }

            if (wallHit || selfHit || rockHit)
                return false;

            DecrementEffects();
            return true;
        }
        private void ApplyFoodEffect(FoodType type)
        {
            switch (type)
            {
                case FoodType.Apple:
                    Score += 1;
                    break;
                case FoodType.GoldenApple:
                    Score += 2;
                    speedBoostTicksLeft = SpeedBoostDurationTicks;
                    break;
                case FoodType.Ghost:
                    Score += 1;
                    ghostTicksLeft = GhostDurationTicks;
                    break;
                case FoodType.Freeze:
                    Score += 1;
                    freezeTicksLeft = FreezeDurationTicks;
                    break;
                case FoodType.Scissors:
                    Score += 1;
                    Snake.Shrink(random.Next(2, 4));
                    break;
            }
        }
        private void DecrementEffects()
        {
            if (ghostTicksLeft > 0)
            {
                ghostTicksLeft--;
                if (ghostTicksLeft == 0 &&
                    (Rocks.Contains(Snake.Body[0]) || Snake.SelfCollision()))
                {
                    ghostTicksLeft = 1;
                }
            }
            if (freezeTicksLeft > 0) freezeTicksLeft--;
            if (speedBoostTicksLeft > 0) speedBoostTicksLeft--;
        }
    }
}
