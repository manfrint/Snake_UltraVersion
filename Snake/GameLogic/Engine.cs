using Snake.Objects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;

namespace Snake.GameLogic
{
    public class Engine
    {
        public List<Point> PreviousBody { get; private set; }
        public Snake1 Snake { get; private set; }
        public Food Food { get; private set; }
        public HashSet<Point> Rocks { get; private set; } = new HashSet<Point>();
        public Dictionary<Point, Point> Teleports { get; private set; } = new Dictionary<Point, Point>();
        public int Score { get; private set; }
        public Level Level { get; private set; }

        public bool IsVictory { get; private set; } = false;

        public const double GhostDurationSeconds = 5.0;
        public const double FreezeDurationSeconds = 5.0;
        public const double SpeedBoostDurationSeconds = 5.0;

        private double ghostSecondsLeft;
        private double freezeSecondsLeft;
        private double speedBoostSecondsLeft;

        public bool IsGhost => ghostSecondsLeft > 0;
        public bool IsFrozen => freezeSecondsLeft > 0;
        public bool IsSpeedBoosted => speedBoostSecondsLeft > 0;
        public int GhostSecondsLeft => (int)Math.Ceiling(ghostSecondsLeft);
        public int FreezeSecondsLeft => (int)Math.Ceiling(freezeSecondsLeft);
        public int SpeedBoostSecondsLeft => (int)Math.Ceiling(speedBoostSecondsLeft);
        /// <summary>
        /// метод изменяющий скорость
        /// </summary>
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

        private readonly int width;
        private readonly int height;
        private readonly Random random;
        private readonly FoodSpawnProbability foodProbability;
        private readonly Stopwatch stopwatch;
        /// <summary>
        /// движок игры
        /// </summary>
        /// <param name="level"></param>
        /// <param name="random"></param>
        public Engine(Level level, Random random = null)
        {
            Level = level;
            width = level.Width;
            height = level.Height;
            this.random = random ?? new Random();
            foodProbability = level.FoodProbability ?? new FoodSpawnProbability();

            stopwatch = new Stopwatch();
            stopwatch.Start();

            if (level.IsMaze)
                GenerateMaze();
            else
                RockGenerator(level.RockCount);

            if (level.TeleportPairs > 0)
                GenerateTeleports(level.TeleportPairs);

            Snake = new Snake1(5, 5, height, width);
            Food = new Food(foodProbability, this.random);
            RegenerateFood();
        }
        /// <summary>
        /// генератор камней
        /// </summary>
        /// <param name="numberOfRocks"></param>
        private void RockGenerator(int numberOfRocks)
        {
            int count = Math.Min(numberOfRocks, width * height - 1);
            var reserved = new HashSet<Point> {new Point(5, 5),new Point(6, 5),new Point(7, 5),new Point(8, 5)};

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
        /// <summary>
        /// генерация лабиринта
        /// </summary>
        private void GenerateMaze()
        {
            int cx = width / 2;
            int cy = height / 2;
            for (int x = 0; x < width; x++)
            {
                if (Math.Abs(x - cx) > 2)
                {
                    Rocks.Add(new Point(x, 0));
                    Rocks.Add(new Point(x, height - 1));
                }
            }

            for (int y = 0; y < height; y++)
            {
                if (Math.Abs(y - cy) > 2)
                {
                    Rocks.Add(new Point(0, y));
                    Rocks.Add(new Point(width - 1, y));
                }
            }
            for (int wx = 5; wx < width - 2; wx += 5)
            {
                int gapY = 3 + ((wx * 7) % Math.Max(1, height - 8));
                for (int y = 2; y < height - 2; y++)
                {
                    if (y == gapY || y == gapY + 1 || y == gapY + 2) continue;
                    if (wx >= 2 && wx <= 8 && y >= 2 && y <= 8) continue;

                    Rocks.Add(new Point(wx, y));
                }
            }
        }
        /// <summary>
        /// генерация телепортов
        /// </summary>
        /// <param name="pairs"></param>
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
                if (Rocks.Contains(a) || Rocks.Contains(b) || a == b) continue;
                if (Teleports.ContainsKey(a) || Teleports.ContainsKey(b)) continue;
                Teleports[a] = b;
                Teleports[b] = a;
            }
        }
        /// <summary>
        /// респавн еды
        /// </summary>
        private void RegenerateFood()
        {
            var occupied = new HashSet<Point>(Rocks);
            foreach (var b in Snake.Body)
            {
                occupied.Add(b);
            }
            foreach (var t in Teleports.Keys)
            {
                occupied.Add(t);
            }
            Food.FoodSpawn(width, height, occupied, Rocks, Level.WallsKill);
        }
        /// <summary>
        /// обрабатывает один шаг игры
        /// </summary>
        /// <returns></returns>
        public bool Tick()
        {
            PreviousBody = new List<Point>(Snake.Body);
            stopwatch.Stop();
            double deltaSeconds = stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();
            if (deltaSeconds > 1.0) deltaSeconds = 1.0;

            bool ateFood = Snake.Body[0] == Food.Position;
            FoodType eatenType = Food.Type;

            bool shouldGrow = ateFood && eatenType != FoodType.Scissors;
            bool wrap = !Level.WallsKill;

            Snake.Move(shouldGrow, wrap);

            if (Teleports.TryGetValue(Snake.Body[0], out Point dest))
            {
                Snake.Body[0] = dest;
                SoundManager.PlayTeleportSound();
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
            if (ateFood)
            {
                SoundManager.PlayEatSound();
                ApplyFoodEffect(eatenType);
                RegenerateFood();
                if (Score >= Level.TargetScore)
                {
                    IsVictory = true;
                    return false;
                }
            }

            DecrementEffects(deltaSeconds);
            return true;

        }
        /// <summary>
        /// метод начисляет очки за еду и эффекты
        /// </summary>
        /// <param name="type"></param>
        private void ApplyFoodEffect(FoodType type)
        {
            switch (type)
            {
                case FoodType.Apple:
                    Score += 1;
                    break;
                case FoodType.GoldenApple:
                    Score += 2;
                    speedBoostSecondsLeft = SpeedBoostDurationSeconds;
                    break;
                case FoodType.Ghost:
                    Score += 1;
                    ghostSecondsLeft = GhostDurationSeconds;
                    break;
                case FoodType.Freeze:
                    Score += 1;
                    freezeSecondsLeft = FreezeDurationSeconds;
                    break;
                case FoodType.Scissors:
                    Score += 1;
                    Snake.Shrink(random.Next(2, 4));
                    break;
            }
        }
        /// <summary>
        /// обработчик эффектов
        /// </summary>
        /// <param name="deltaSeconds"></param>
        private void DecrementEffects(double deltaSeconds)
        {
            if (ghostSecondsLeft > 0)
            {
                ghostSecondsLeft -= deltaSeconds;
                if (ghostSecondsLeft <= 0)
                {
                    ghostSecondsLeft = 0;
                    if (Rocks.Contains(Snake.Body[0]) || Snake.SelfCollision())
                    {
                        ghostSecondsLeft = 0.1;
                    }
                }
            }
            if (freezeSecondsLeft > 0)
            {
                freezeSecondsLeft -= deltaSeconds;
                if (freezeSecondsLeft < 0) freezeSecondsLeft = 0;
            }
            if (speedBoostSecondsLeft > 0)
            {
                speedBoostSecondsLeft -= deltaSeconds;
                if (speedBoostSecondsLeft < 0) speedBoostSecondsLeft = 0;
            }
        }
    }
}
