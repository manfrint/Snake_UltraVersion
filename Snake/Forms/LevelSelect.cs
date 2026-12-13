using Snake.GameLogic;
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
    public partial class LevelSelect : Form
    {
        public LevelSelect()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e) => StartLevel(Levels.Level1);

        private void button3_Click(object sender, EventArgs e) => StartLevel(Levels.Level2);


        private void button4_Click(object sender, EventArgs e) => StartLevel(Levels.Level3);

        /// <summary>
        /// метод начинающий уровень
        /// </summary>
        /// <param name="level"></param>
        private void StartLevel(Level level)
        {
            Hide();
            using (var game = new GameForm(level))
            {
                var result = game.ShowDialog(this);

                if (result == DialogResult.Abort)
                {
                    DialogResult = DialogResult.Abort;
                    Close();
                    return;
                }
            }
            Show();
        }

    }
}
