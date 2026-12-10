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
        public Dictionary<Point, Point> Teleports { get; private set; } = new Dictionary<Point, Point>();
        public Level Level { get; private set; }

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

        public Engine(Level level, Random random = null)
        {

            Level = level;
            width = level.Width;
            height = level.Height;
            this.random = random ?? new Random();
            foodProbability = level.FoodProbability ?? new FoodSpawnProbability();

            if (level.IsMaze)
            {
                GenerateMaze();
            }
            else
                RockGenerator(level.RockCount);

            if (level.TeleportPairs > 0)
            {
                GenerateTeleports(level.TeleportPairs);
            }
                

            Snake = new Snake1(5, 5, height, width);
            Food = new Food(foodProbability, this.random);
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
            int count = Math.Min(numberOfRocks, width * height - 1);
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
        private void GenerateMaze()
        {
            for (int wx = 5; wx < width - 2; wx += 5)
            {
                int gapY = 3 + ((wx * 7) % Math.Max(1, height - 8));
                for (int y = 2; y < height - 2; y++)
                {
                    if (y == gapY || y == gapY + 1 || y == gapY + 2)
                    {
                        continue;
                    }
                    if (wx >= 2 && wx <= 8 && y >= 2 && y <= 8)
                    {
                        continue;
                    }
                    Rocks.Add(new Point(wx, y));
                }
            }
        }
        private void GenerateTeleports(int pairs)
        {
            var candidates = new List<(Point, Point)>
            {
                (new Point(2, 2), new Point(width - 3, height - 3)),
                (new Point(width - 3, 2), new Point(2, height - 3)),
                (new Point(width / 2, 2), new Point(width / 2, height - 3)),
            };

            for (int i = 0; i < pairs && i < candidates.Count; i++)
            {
                var (a, b) = candidates[i];
                if (Rocks.Contains(a) || Rocks.Contains(b) || a == b)
                {
                    continue;
                }
                if (Teleports.ContainsKey(a) || Teleports.ContainsKey(b))
                {
                    continue;
                }
                Teleports[a] = b;
                Teleports[b] = a;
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
            bool wrap = !Level.WallsKill;

            Snake.Move(shouldGrow, wrap);

            if (Teleports.TryGetValue(Snake.Body[0], out Point dest))
                Snake.Body[0] = dest;

            if (ateFood)
            {
                ApplyFoodEffect(eatenType);
                FoodGenerator();
            }

            bool wallHit = Level.WallsKill && Snake.WallCollision();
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
