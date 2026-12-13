using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake.GameLogic
{
    public static class Levels
    {
        /// <summary>
        /// 1 уровень
        /// </summary>
        public static Level Level1 => new Level
        {
            Number = 1,
            Name = "Классика",
            Width = 20,
            Height = 20,
            RockCount = 20,
            WallsKill = false,
            IsMaze = false,
            TeleportPairs = 0,
            BaseInterval = 160,
            TargetScore = 5,
            FoodProbability = new FoodSpawnProbability
            {
                Apple = 70,
                GoldenApple = 15,
                Ghost = 5,
                Freeze = 5,
                Scissors = 5
            }
        };
        /// <summary>
        /// 2 уровень
        /// </summary>
        public static Level Level2 => new Level
        {
            Number = 2,
            Name = "Стены",
            Width = 26,
            Height = 26,
            RockCount = 30,
            WallsKill = true,
            IsMaze = false,
            TeleportPairs = 0,
            BaseInterval = 130,
            TargetScore = 35,
            FoodProbability = new FoodSpawnProbability
            {
                Apple = 70,
                GoldenApple = 15,
                Ghost = 5,
                Freeze = 5,
                Scissors = 5
            }
        };
        /// <summary>
        /// 3 уровень
        /// </summary>
        public static Level Level3 => new Level
        {
            Number = 3,
            Name = "Лабиринт",
            Width = 40,
            Height = 30,
            RockCount = 0,
            WallsKill = false,
            IsMaze = true,
            TeleportPairs = 2,
            BaseInterval = 110,
            TargetScore = 50,
            FoodProbability = new FoodSpawnProbability
            {
                Apple = 70,
                GoldenApple = 15,
                Ghost = 5,
                Freeze = 5,
                Scissors = 5
            }
        };

        public static Level[] All => new[] { Level1, Level2, Level3 };
    }
}
