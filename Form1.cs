using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_11
{
    public partial class Form1 : Form
    {
        private int snowY;
        private double angle = 0;
        private int centerX;
        private int amplitude = 50;  // ширина волны
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();

            centerX = this.ClientSize.Width / 2;
            snowY = 0;

            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            timerSnow.Start();
            buttonStart.Enabled = false;
            buttonStop.Enabled = true;
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            timerSnow.Stop();
            buttonStart.Enabled = true;
            buttonStop.Enabled = false;
        }

        private void timerSnow_Tick(object sender, EventArgs e)
        {
            snowY += 1;
            angle += 0.03;  // скорость волны

            // Если долетела до низа — возвращаем наверх
            if (snowY > this.ClientSize.Height)
            {
                snowY = 0;
                angle = 0;
                // Можно менять центр, чтобы каждый раз по-разному
                centerX = rand.Next(50, this.ClientSize.Width - 50);
            }

            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Вычисляем X по синусоиде
            int snowX = centerX + (int)(amplitude * Math.Sin(angle));

            Font font = new Font("Arial", 80, FontStyle.Bold);
            g.DrawString("*", font, Brushes.White, snowX, snowY);
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

