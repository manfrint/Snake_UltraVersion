using Snake.GameLogic;
using Snake.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private int cell = 20;
        private int offsetX = 0;
        private int offsetY = 0;

        private readonly Level level;

        public GameForm(Level level)
        {
            InitializeComponent();
            this.level = level;
            Text = $"Змейка — Уровень {level.Number}: {level.Name}";
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            engine = new Engine(level);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;
            DoubleBuffered = true;

            if (ClientSize.Width < 400 || ClientSize.Height < 400)
                ClientSize = new Size(700, 700);

            Resize += (s, ev) => RecalculateCell();
            RecalculateCell();

            timer = new Timer { Interval = level.BaseInterval };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void RecalculateCell()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            int newCell = Math.Min(
                ClientSize.Width / level.Width,
                ClientSize.Height / level.Height);
            if (newCell < 8) newCell = 8;
            cell = newCell;

            offsetX = (ClientSize.Width - level.Width * cell) / 2;
            offsetY = (ClientSize.Height - level.Height * cell) / 2;

            Invalidate();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!engine.Tick())
            {
                timer.Stop();
                ShowGameOver();
                return;
            }
            UpdateTimerInterval();
            Invalidate();
        }

        private void UpdateTimerInterval()
        {
            int newInterval = (int)(level.BaseInterval * engine.SpeedMultiplier);
            if (newInterval < 60) newInterval = 60;
            if (newInterval > 900) newInterval = 900;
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

            g.TranslateTransform(offsetX, offsetY);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            foreach (var rock in engine.Rocks)
                g.FillRectangle(Brushes.DimGray, rock.X * cell, rock.Y * cell, cell, cell);

            foreach (var tp in engine.Teleports.Keys)
                DrawTeleport(g, tp);

            DrawFood(g, engine.Food);

            Brush bodyBrush = Brushes.ForestGreen;
            SolidBrush ghostBrush = null;
            if (engine.IsGhost)
            {
                ghostBrush = new SolidBrush(Color.FromArgb(120, 100, 200, 100));
                bodyBrush = ghostBrush;
            }

            for (int i = engine.Snake.Body.Count - 1; i >= 1; i--)
            {
                var p = engine.Snake.Body[i];
                g.FillRectangle(bodyBrush, p.X * cell, p.Y * cell, cell, cell);
            }
            if (ghostBrush != null) ghostBrush.Dispose();
            var head = engine.Snake.Body[0];
            var headRect = new Rectangle(head.X * cell, head.Y * cell, cell, cell);
            if (engine.IsGhost)
            {
                using (var hb = new SolidBrush(Color.FromArgb(180, 150, 220, 150)))
                    g.FillRectangle(hb, headRect);
            }
            g.DrawImage(Properties.Resources.Venomancer_mapicon_dota2_gameasset, headRect);
            g.ResetTransform();
            g.InterpolationMode = InterpolationMode.Default;
            g.PixelOffsetMode = PixelOffsetMode.Default;
            DrawHud(g);
        }

        private void DrawTeleport(Graphics g, Point tp)
        {
            var rect = new Rectangle(tp.X * cell, tp.Y * cell, cell, cell);
            using (var b = new SolidBrush(Color.FromArgb(160, 150, 80, 220)))
                g.FillEllipse(b, rect);
            using (var p = new Pen(Color.MediumPurple, Math.Max(2, cell / 12f)))
                g.DrawEllipse(p, rect);
            using (var f = new Font("Segoe UI Symbol", cell * 0.5f))
            {
                var size = g.MeasureString("◉", f);
                g.DrawString("◉", f, Brushes.White,
                    rect.X + (cell - size.Width) / 2,
                    rect.Y + (cell - size.Height) / 2);
            }
        }

        private void DrawFood(Graphics g, Food food)
        {
            var p = food.Position;
            var rect = new Rectangle(p.X * cell, p.Y * cell, cell, cell);

            switch (food.Type)
            {
                case FoodType.Apple:
                    g.FillEllipse(Brushes.Red, rect);
                    break;
                case FoodType.GoldenApple:
                    g.FillEllipse(Brushes.Gold, rect);
                    using (var pen = new Pen(Color.DarkGoldenrod, Math.Max(2, cell / 15f)))
                        g.DrawEllipse(pen, rect);
                    break;
                case FoodType.Ghost:
                    using (var b = new SolidBrush(Color.FromArgb(140, 200, 200, 255)))
                        g.FillEllipse(b, rect);
                    break;
                case FoodType.Freeze:
                    g.FillEllipse(Brushes.LightBlue, rect);
                    DrawCenteredSymbol(g, "❄", rect, Brushes.White);
                    break;
                case FoodType.Scissors:
                    g.FillEllipse(Brushes.Silver, rect);
                    DrawCenteredSymbol(g, "✂", rect, Brushes.Black);
                    break;
            }
        }

        private void DrawCenteredSymbol(Graphics g, string symbol, Rectangle rect, Brush brush)
        {
            using (var f = new Font("Segoe UI Symbol", cell * 0.5f))
            {
                var size = g.MeasureString(symbol, f);
                g.DrawString(symbol, f, brush,
                    rect.X + (cell - size.Width) / 2,
                    rect.Y + (cell - size.Height) / 2);
            }
        }

        private void DrawHud(Graphics g)
        {
            float fontSize = Math.Max(10f, Math.Min(28f, cell * 0.45f));
            using (var font = new Font("Segoe UI", fontSize, FontStyle.Bold))
            {
                g.DrawString($"Ур.{level.Number}  Очки: {engine.Score}",
                             font, Brushes.White, 8, 8);
                int x = ClientSize.Width - (int)g.MeasureString("Ускорение: 5с", font).Width - 10;
                int y = 8;

                if (engine.IsSpeedBoosted)
                {
                    g.DrawString($"Ускорение: {engine.SpeedBoostSecondsLeft}с", font, Brushes.Gold, x, y);
                    y += (int)font.GetHeight() + 2;
                }
                if (engine.IsGhost)
                {
                    g.DrawString($"Призрак: {engine.GhostSecondsLeft}с", font, Brushes.LightCyan, x, y);
                    y += (int)font.GetHeight() + 2;
                }
                if (engine.IsFrozen)
                {
                    g.DrawString($"Заморозка: {engine.FreezeSecondsLeft}с", font, Brushes.LightBlue, x, y);
                }
            }
        }
        private void ShowGameOver()
        {
            using (var go = new Message(level, engine.Score))
            {
                var result = go.ShowDialog(this);

                if (result == DialogResult.Retry)
                {
                    RestartGame();
                }
                else if (result == DialogResult.Abort)
                {
                    DialogResult = DialogResult.Abort;
                    Close();
                }
                else
                {
                    DialogResult = DialogResult.Abort;
                    Close();
                }
            }
        }

        private void RestartGame()
        {
            engine = new Engine(level);
            timer.Interval = level.BaseInterval;
            timer.Start();
            Invalidate();
        }
    }
}
