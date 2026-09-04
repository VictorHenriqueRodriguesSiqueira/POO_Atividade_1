using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lançamento_obliquo
{
    public partial class Form1 : Form
    {
        double speedX, speedY;
        double x0, y0;
        double time = 0;

        double fatorTimer = 5;
        const double g = 9.8;

        private void timer1_Tick(object sender, EventArgs e)
        {
            time += 0.02 * fatorTimer;

            double x = x0 + speedX * time;

            double y = y0 - (speedY * time) + (g * time * time) / 2;

            pctBall.Left = (int)x;
            pctBall.Top = (int)y;

            if(pctBall.Bottom >= ClientSize.Height)
            {
                timer1.Stop();
            }
        }

        private void txtVelocidadeX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            if(e.KeyChar == '-' && txtVelocidadeX.SelectionStart != 0)
            {
                e.Handled = true;
            }
        }

        private void txtVelocidadeY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '-' && txtVelocidadeY.SelectionStart != 0)
            {
                e.Handled = true;
            }
        }

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 20;
        }

        private void btnLancar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVelocidadeX.Text) || string.IsNullOrWhiteSpace(txtVelocidadeY.Text))
                {
                    MessageBox.Show("Digite a velocidade X e a velocidade Y!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            speedX = double.Parse(txtVelocidadeX.Text);
            speedY = double.Parse(txtVelocidadeY.Text);

            x0 = pctBall.Left;
            y0 = pctBall.Top;

            time = 0;
            timer1.Start();
        }
    }
}
