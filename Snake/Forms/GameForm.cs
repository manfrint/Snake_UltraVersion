using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.GameLogic;

namespace Snake.Forms
{
    public partial class GameForm : Form
    {
        private Engine engine;
        private Timer timer;
        private const int Cell = 25;
        public GameForm()
        {
            InitializeComponent();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            engine = new Engine(20, 20, 15); // поле 20x20, 15 камней

            timer = new Timer { Interval = 250 };
            timer.Tick += Timer_Tick;
            timer.Start();

            KeyPreview = true;
            DoubleBuffered = true; 
            ClientSize = new Size(20 * Cell, 20 * Cell);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!engine.Tick())
            {
                timer.Stop();
                MessageBox.Show($"Game Over\nОчки: {engine.Score}");
            }
            Invalidate();
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up: engine.Snake.Movement.SetDirection("Up"); break;
                case Keys.Down: engine.Snake.Movement.SetDirection("Down"); break;
                case Keys.Left: engine.Snake.Movement.SetDirection("Left"); break;
                case Keys.Right: engine.Snake.Movement.SetDirection("Right"); break;
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.Clear(Color.Olive);
            foreach (var rock in engine.Rocks)
            {

                g.FillRectangle(Brushes.DimGray, rock.X * Cell, rock.Y * Cell, Cell, Cell);
            }

            var ap = engine.Apples.Position;

            g.FillEllipse(Brushes.Red, ap.X * Cell, ap.Y * Cell, Cell, Cell);

            for (int i = engine.Snake.Body.Count - 1; i >= 1; i--)
            {
                var p = engine.Snake.Body[i];

                g.FillRectangle(Brushes.ForestGreen, p.X * Cell, p.Y * Cell, Cell, Cell);
            }

            var head = engine.Snake.Body[0];
            var headRect = new Rectangle(head.X * Cell, head.Y * Cell, Cell, Cell);
            g.DrawImage(Properties.Resources.Venomancer_mapicon_dota2_gameasset, headRect);


            g.DrawString($"Очки: {engine.Score}", this.Font, Brushes.White, 5, 5);
        }
    }
}
