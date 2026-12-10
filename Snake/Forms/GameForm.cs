using Snake.GameLogic;
using Snake.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake.Forms
{
    public partial class GameForm : Form
    {
        private Engine engine;
        private Timer timer;
        private const int Cell = 50;
        private const int BaseInterval = 250;
        private const int FieldSize = 20;

        public GameForm()
        {
            InitializeComponent();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            engine = new Engine(FieldSize, FieldSize, 15);

            ClientSize = new Size(FieldSize * Cell, FieldSize * Cell);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;
            DoubleBuffered = true;

            timer = new Timer { Interval = BaseInterval };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!engine.Tick())
            {
                timer.Stop();
                MessageBox.Show($"Game Over\nОчки: {engine.Score}", "Конец игры");
                return;
            }

            UpdateTimerInterval();
            Invalidate();
        }

        private void UpdateTimerInterval()
        {
            int newInterval = (int)(BaseInterval * engine.SpeedMultiplier);
            if (newInterval < 60) newInterval = 60;
            if (newInterval > 800) newInterval = 800;
            if (timer.Interval != newInterval) timer.Interval = newInterval;
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up: engine.Snake.Movement.SetDirection("Up"); e.Handled = true; break;
                case Keys.Down: engine.Snake.Movement.SetDirection("Down"); e.Handled = true; break;
                case Keys.Left: engine.Snake.Movement.SetDirection("Left"); e.Handled = true; break;
                case Keys.Right: engine.Snake.Movement.SetDirection("Right"); e.Handled = true; break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (engine == null) return;

            var g = e.Graphics;
            g.Clear(Color.Olive);

            foreach (var rock in engine.Rocks)
            {
                var rect = new Rectangle(rock.X * Cell, rock.Y * Cell, Cell, Cell);
                g.DrawImage(Properties.Resources.bomb, rect);
            }   


            DrawFood(g, engine.Food);

            Brush bodyBrush = engine.IsGhost
                ? new SolidBrush(Color.FromArgb(120, 100, 200, 100))
                : Brushes.ForestGreen;

            for (int i = engine.Snake.Body.Count - 1; i >= 1; i--)
            {
                var p = engine.Snake.Body[i];
                g.FillRectangle(bodyBrush, p.X * Cell, p.Y * Cell, Cell, Cell);
            }
            if (engine.IsGhost) ((SolidBrush)bodyBrush).Dispose();

            var head = engine.Snake.Body[0];
            var headRect = new Rectangle(head.X * Cell, head.Y * Cell, Cell, Cell);
            if (engine.IsGhost)
                g.FillRectangle(new SolidBrush(Color.FromArgb(180, 150, 220, 150)), headRect);
            g.DrawImage(Properties.Resources.Venomancer_mapicon_dota2_gameasset, headRect);


            g.DrawString($"Очки: {engine.Score}", this.Font, Brushes.White, 5, 5);
            DrawEffects(g);
        }

        private void DrawFood(Graphics g, Food food)
        {
            var p = food.Position;
            var rect = new Rectangle(p.X * Cell, p.Y * Cell, Cell, Cell);

            switch (food.Type)
            {
                case FoodType.Apple:
                    g.FillEllipse(Brushes.Red, rect);
                    break;

                case FoodType.GoldenApple:
                    g.FillEllipse(Brushes.Gold, rect);
                    using (var pen = new Pen(Color.DarkGoldenrod, 2))
                        g.DrawEllipse(pen, rect);
                    break;

                case FoodType.Ghost:
                    using (var b = new SolidBrush(Color.FromArgb(140, 200, 200, 255)))
                        g.FillEllipse(b, rect);
                    break;

                case FoodType.Freeze:
                    g.FillEllipse(Brushes.LightBlue, rect);
                    using (var f = new Font("Segoe UI Symbol", 12))
                        g.DrawString("❄", f, Brushes.White, rect.X + 6, rect.Y + 3);
                    break;

                case FoodType.Scissors:
                    g.FillEllipse(Brushes.Silver, rect);
                    using (var f = new Font("Segoe UI Symbol", 11))
                        g.DrawString("✂", f, Brushes.Black, rect.X + 6, rect.Y + 4);
                    break;
            }
        }

        private void DrawEffects(Graphics g)
        {
            int x = ClientSize.Width - 170;
            int y = 5;

            if (engine.IsSpeedBoosted)
            {
                g.DrawString($"Ускорение: {engine.SpeedBoostTicksLeft}", this.Font, Brushes.Gold, x, y);
                y += 18;
            }
            if (engine.IsGhost)
            {
                g.DrawString($"Призрак: {engine.GhostTicksLeft}", this.Font, Brushes.LightCyan, x, y);
                y += 18;
            }
            if (engine.IsFrozen)
            {
                g.DrawString($"Заморозка: {engine.FreezeTicksLeft}", this.Font, Brushes.LightBlue, x, y);
            }
        }
    }
}
