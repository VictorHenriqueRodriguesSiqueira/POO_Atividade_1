using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula_2
{
    public partial class Form1 : Form
    {
        int count = 0;

        int delta_x = 10, delta_y = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            //timer1.Start();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            //timer1.Stop();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();

            //pct.BackgroundImage = Image.FromFile("C:\\Users\\fdwes\\OneDrive\\Desktop\\Unifesp\\POO\\aula_2\\warning2.png");
        }

        private void pct_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int formW = this.Size.Width-15, formH = this.Size.Height-40;
            int pctW = pct.Size.Width, pctH = pct.Size.Height;

            int location_x = pct.Location.X, location_y = pct.Location.Y;

            location_x += delta_x;
            location_y += delta_y;

            if ((location_x > (formW - pctW)) || (location_x < 0))
            {
                delta_x = -delta_x;
            }
            else
            {
                pct.Location = new Point(location_x, location_y);
            }
            if ((location_y > (formH - pctH)) || (location_y < 0))
            {
                delta_y = -delta_y;
            }
            else
            {
                pct.Location = new Point(location_x, location_y);
            }

            count += 11;
            /*
            lbl1.Text = Convert.ToString(count);
            */

            //int resto = (count % 2) + 1;

            //if (resto == 1)
            //{
            //pct.BackgroundImage = Image.FromFile("");
            //}
            //if (resto == 2)
            //{
            //pct.BackgroundImage = Image.FromFile("");
            //}
        }
    }
}
