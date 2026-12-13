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
    public partial class Message : Form
    {
        public Message()
        {
            InitializeComponent();
        }
        /// <summary>
        /// выводит результат игры
        /// </summary>
        /// <param name="level"></param>
        /// <param name="score"></param>
        /// <param name="isVictory"></param>
         public Message(Level level, int score, bool isVictory)
        {
            InitializeComponent();

            if (isVictory)
            {
                label1.Text = "ПОБЕДА!";
            }
            else
            {
                label1.Text = "Игра окончена";
            }

            label2.Text = $"Уровень {level.Number}: {level.Name}";
            label3.Text = $"Ваш счёт: {score} / {level.TargetScore}";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
            Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
            Close();
        }
    }
}
