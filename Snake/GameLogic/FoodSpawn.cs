using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake.GameLogic
{
    public class FoodSpawnProbability
    {
        public int Apple { get; set; } = 60;
        public int GoldenApple { get; set; } = 15;
        public int Ghost { get; set; } = 10;
        public int Freeze { get; set; } = 10;
        public int Scissors { get; set; } = 5;

        public int Total => Apple + GoldenApple + Ghost + Freeze + Scissors;
        /// <summary>
        /// спавн еды
        /// </summary>
        /// <param name="random"></param>
        /// <returns></returns>
        public FoodType Roll(Random random)
        {
            int r = random.Next(0, Total);
            if (r < Apple) return FoodType.Apple; r -= Apple;
            if (r < GoldenApple) return FoodType.GoldenApple; r -= GoldenApple;
            if (r < Ghost) return FoodType.Ghost; r -= Ghost;
            if (r < Freeze) return FoodType.Freeze;
            return FoodType.Scissors;
        }
    }
}
