using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake.GameLogic
{
    public class Level
    {
        public int Number { get; set; }
        public string Name { get; set; }

        public int Width { get; set; } = 20;
        public int Height { get; set; } = 20;
        public int RockCount { get; set; } = 5;

        public bool WallsKill { get; set; } = false;

        public bool IsMaze { get; set; } = false;

        public int TeleportPairs { get; set; } = 0;

        public FoodSpawnProbability FoodProbability { get; set; } = new FoodSpawnProbability();

        public int BaseInterval { get; set; } = 250;

        public int TargetScore { get; set; } = 10;
    }
}
