using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake.GameLogic
{
    public static class GameSettings
    {
        public static int BaseSpeedMs { get; set; } = 200;
        public static double AccelerationCoefficient { get; set; } = 0.96;
        public static int GridSize { get; set; } = 20;
        public static bool WallsKill { get; set; } = true;
    }
}
