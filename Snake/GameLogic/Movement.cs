using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake.GameLogic
{
    public class Movement
    {
        public string NextDirection => nextDirection;
        private string direction = "Right";
        private string nextDirection = "Right";

        public string Direction => direction;
        /// <summary>
        /// обновление направления движения
        /// </summary>
        /// <param name="newDirection"></param>
        public void SetDirection(string newDirection)
        {
            if ((newDirection == "Up" && direction != "Down") ||
               (newDirection == "Down" && direction != "Up") ||
               (newDirection == "Left" && direction != "Right") ||
               (newDirection == "Right" && direction != "Left"))
            {
                nextDirection = newDirection;
            }
        }
        /// <summary>
        /// обновление
        /// </summary>
        public void Update()
        {
            direction = nextDirection;
        }
        /// <summary>
        /// метод получающий направление движения
        /// </summary>
        /// <param name="currentHead"></param>
        /// <returns></returns>
        public Point GetNextPosition(Point currentHead)
        {
            switch (direction)
            {
                case "Up":
                    return new Point(currentHead.X, currentHead.Y - 1);
                case "Down":
                    return new Point(currentHead.X, currentHead.Y + 1);
                case "Left":
                    return new Point(currentHead.X - 1, currentHead.Y);
                case "Right":
                    return new Point(currentHead.X + 1, currentHead.Y);
                default:
                    return currentHead;
            }
        }

    }
}
