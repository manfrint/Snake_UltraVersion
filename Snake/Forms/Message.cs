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
        public Message(Level level, int score)
        {
            InitializeComponent();

            label1.Text = "Игра окончена";
            label2.Text = $"Уровень {level.Number}: {level.Name}";
            label3.Text = $"Ваш счёт: {score}";

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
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
