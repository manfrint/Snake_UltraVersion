using Snake.GameLogic;
using Snake.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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
        private Stopwatch gameStopwatch;
        private double tickAccumulator = 0;
        private int currentTickInterval = 250;

        private int cell = 20;
        private int offsetX = 0;
        private int offsetY = 0;
        private readonly Level level;
        /// <summary>
        /// загрузка параметров уровней
        /// </summary>
        /// <param name="baseLevel"></param>
        public GameForm(Level baseLevel)
        {
            InitializeComponent();
            level = new Level
            {
                Number = baseLevel.Number,
                Name = baseLevel.Name,
                Width = GameSettings.GridSize,
                Height = GameSettings.GridSize,
                BaseInterval = GameSettings.BaseSpeedMs,
                WallsKill = GameSettings.WallsKill,
                RockCount = baseLevel.RockCount,
                IsMaze = baseLevel.IsMaze,
                TeleportPairs = baseLevel.TeleportPairs,
                FoodProbability = baseLevel.FoodProbability,
                TargetScore = baseLevel.TargetScore
            };

            Text = $"Змейка — Уровень {level.Number}: {level.Name}";
        }
        /// <summary>
        /// загрузка игровой формы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GameForm_Load(object sender, EventArgs e)
        {
            if (level == null) return;
            SoundManager.PlayBgmFromResource(Properties.Resources.ost, ".wav");
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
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
            gameStopwatch = new Stopwatch();
            currentTickInterval = level.BaseInterval;

            timer = new Timer { Interval = 15 };
            timer.Tick += Timer_Tick;
            gameStopwatch.Start();
            timer.Start();
        }
        /// <summary>
        /// пересчитывает границы для полноэкранного режима
        /// </summary>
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
        /// <summary>
        /// таймер
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed) return;

            double deltaMs = gameStopwatch.Elapsed.TotalMilliseconds;
            gameStopwatch.Restart();

            if (deltaMs > 100) deltaMs = 100;
            tickAccumulator += deltaMs;

            if (tickAccumulator >= currentTickInterval)
            {
                tickAccumulator -= currentTickInterval;
                if (tickAccumulator > currentTickInterval) tickAccumulator = currentTickInterval;

                if (!engine.Tick())
                {
                    timer.Stop();

                    if (engine.IsVictory)
                    {
                        SoundManager.PlayVictorySound();
                    }
                    else
                    {
                        SoundManager.PlayGameOverSound();
                    }

                    ShowGameOver(engine.IsVictory);
                    return;
                }

                double progressiveSpeed = Math.Pow(0.98, engine.Score);
                currentTickInterval = (int)(level.BaseInterval * progressiveSpeed * engine.SpeedMultiplier);
                if (currentTickInterval < 50) currentTickInterval = 50;
                if (currentTickInterval > 900) currentTickInterval = 900;
            }

            Invalidate();
        }
        /// <summary>
        /// метод показывает форму окончания игры
        /// </summary>
        /// <param name="isVictory"></param>
        private void ShowGameOver(bool isVictory)
        {
            using (var go = new Message(level, engine.Score, isVictory))
            {
                var result = go.ShowDialog(this);

                if (result == DialogResult.Retry)
                {
                    RestartGame();
                }
                else
                {
                    DialogResult = DialogResult.Abort;
                    Close();
                }
            }
        }
        /// <summary>
        /// перезапуск игры
        /// </summary>
        private void RestartGame()
        {
            engine = new Engine(level);
            tickAccumulator = 0;
            currentTickInterval = GameSettings.BaseSpeedMs;
            gameStopwatch.Restart();
            timer.Start();
            Invalidate();
        }
        /// <summary>
        /// обработчик нажатия на клавиши
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (engine == null) return;

            string newDir = null;
            switch (e.KeyCode)
            {
                case Keys.Up: newDir = "Up"; break;
                case Keys.Down: newDir = "Down"; break;
                case Keys.Left: newDir = "Left"; break;
                case Keys.Right: newDir = "Right"; break;
            }

            if (newDir != null)
            {
                string oldNextDir = engine.Snake.Movement.NextDirection;
                engine.Snake.Movement.SetDirection(newDir);

                if (engine.Snake.Movement.NextDirection != oldNextDir && tickAccumulator > currentTickInterval * 0.5)
                {
                    tickAccumulator = currentTickInterval;
                }
                e.Handled = true;
            }
        }
       /// <summary>
       /// отрисовывает все объекты
       /// </summary>
       /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (engine == null) return;

            var g = e.Graphics;

            Color frameColor = Color.FromArgb(63, 6, 12);
            g.Clear(frameColor);

            int fieldWidthPx = level.Width * cell;
            int fieldHeightPx = level.Height * cell;
            var fieldRect = new Rectangle(offsetX, offsetY, fieldWidthPx, fieldHeightPx);

            using (var fieldBrush = new SolidBrush(Color.FromArgb(65, 75, 25)))
                g.FillRectangle(fieldBrush, fieldRect);

            using (var borderPen = new Pen(Color.FromArgb(30, 3, 6), 6))
                g.DrawRectangle(borderPen, Rectangle.Inflate(fieldRect, 3, 3));

            using (var innerPen = new Pen(Color.FromArgb(90, 70, 30), 2))
                g.DrawRectangle(innerPen, Rectangle.Inflate(fieldRect, -1, -1));

            g.TranslateTransform(offsetX, offsetY);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            foreach (var rock in engine.Rocks)
            {
                using (var rockBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    g.FillRectangle(rockBrush, rock.X * cell, rock.Y * cell, cell, cell);
                }
            }

            foreach (var tp in engine.Teleports.Keys)
                DrawTeleport(g, tp);

            DrawFood(g, engine.Food);

            double t = (double)tickAccumulator / currentTickInterval;
            if (t > 1.0) t = 1.0;
            if (t < 0) t = 0;
            DrawSnake(g, t);

            g.ResetTransform();
            g.InterpolationMode = InterpolationMode.Default;
            g.PixelOffsetMode = PixelOffsetMode.Default;

            DrawHud(g);
        }
        /// <summary>
        /// отрисовывает змейку
        /// </summary>
        /// <param name="g"></param>
        /// <param name="t"></param>
        private void DrawSnake(Graphics g, double t)
        {
            var curr = engine.Snake.Body;
            var prev = engine.PreviousBody;

            if (prev == null || prev.Count == 0)
            {
                prev = curr;
                t = 1.0;
            }
            SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(171, 181, 27));
            SolidBrush ghostBrush = null;

            if (engine.IsGhost)
            {
                ghostBrush = new SolidBrush(Color.FromArgb(120, 171, 181, 27));
                bodyBrush = ghostBrush;
            }

            for (int i = curr.Count - 1; i >= 0; i--)
            {
                PointF pos;
                if (i < prev.Count)
                    pos = Interpolate(prev[i], curr[i], t);
                else
                    pos = new PointF(curr[i].X, curr[i].Y);

                var rect = new RectangleF(pos.X * cell, pos.Y * cell, cell, cell);

                if (i == 0)
                {
                    if (engine.IsGhost)
                    {
                        using (var hb = new SolidBrush(Color.FromArgb(180, 171, 181, 27)))
                            g.FillRectangle(hb, rect);
                    }
                    g.DrawImage(Properties.Resources.Venomancer_mapicon_dota2_gameasset, rect);
                }
                else
                {
                    g.FillRectangle(bodyBrush, rect);
                }
            }
            if (ghostBrush != null) ghostBrush.Dispose();
            else bodyBrush.Dispose();
        }
        /// <summary>
        /// интерполяция
        /// </summary>
        /// <param name="prev"></param>
        /// <param name="curr"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        private PointF Interpolate(Point prev, Point curr, double t)
        {
            if (Math.Abs(prev.X - curr.X) > 1 || Math.Abs(prev.Y - curr.Y) > 1)
                return new PointF(curr.X, curr.Y);

            return new PointF(
                (float)(prev.X + (curr.X - prev.X) * t),
                (float)(prev.Y + (curr.Y - prev.Y) * t)
            );
        }
        /// <summary>
        /// отрисовывает телепорты
        /// </summary>
        /// <param name="g"></param>
        /// <param name="tp"></param>
        private void DrawTeleport(Graphics g, Point tp)
        {
            var rect = new Rectangle(tp.X * cell, tp.Y * cell, cell, cell);
            using (var b = new SolidBrush(Color.FromArgb(160, 150, 80, 220)))
                g.FillEllipse(b, rect);
            using (var p = new Pen(Color.MediumPurple, Math.Max(2, cell / 12f)))
                g.DrawEllipse(p, rect);
            using (var f = new Font("Franklin Gothic Medium", cell * 0.5f))
            {
                var size = g.MeasureString("◉", f);
                g.DrawString("◉", f, Brushes.White,
                    rect.X + (cell - size.Width) / 2,
                    rect.Y + (cell - size.Height) / 2);
            }
        }
        /// <summary>
        /// отрисовывает еду
        /// </summary>
        /// <param name="g"></param>
        /// <param name="food"></param>
        private void DrawFood(Graphics g, Food food)
        {
            var p = food.Position;
            var rect = new Rectangle(p.X * cell, p.Y * cell, cell, cell);

            switch (food.Type)
            {
                case FoodType.Apple:
                    g.DrawImage(Properties.Resources.apple, rect);
                    break;
                case FoodType.GoldenApple:
                    g.DrawImage(Properties.Resources.gold, rect);
                    break;
                case FoodType.Ghost:
                    g.DrawImage(Properties.Resources.invis, rect);
                    break;
                case FoodType.Freeze:
                    g.DrawImage(Properties.Resources.snow, rect);
                    break;
                case FoodType.Scissors:
                    g.DrawImage(Properties.Resources.noznici, rect);
                    break;
            }
        }
        /// <summary>
        /// отрисовка Hud
        /// </summary>
        /// <param name="g"></param>
        private void DrawHud(Graphics g)
        {
            float fontSize = Math.Max(10f, Math.Min(28f, cell * 0.45f));
            using (var font = new Font("Franklin Gothic Medium", fontSize, FontStyle.Bold))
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
        /// <summary>
        /// выключает музыку и прекращает работу таймера
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            SoundManager.StopBgm();
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
        }
    }
}
