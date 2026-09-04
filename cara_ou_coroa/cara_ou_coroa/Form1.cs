using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cara_ou_coroa
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        int count = 0;
        int countTick = 10;

        bool cara = true;

        string escolhaUsuario = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            count++;

            if (cara)
            {
                pct2.Visible = false;
                pct1.Visible = true;

                cara = false;
            }
            else
            {
                pct2.Visible = true;
                pct1.Visible = false;

                cara = true;
            }

            if(count >= countTick)
            {
                timer1.Stop();

                int result = rnd.Next(2);

                string finalResult;

                if(result == 0)
                {
                    finalResult = "cara";

                    pct2.Visible = true;
                    pct1.Visible = false;
                }
                else
                {
                    finalResult = "coroa";

                    pct2.Visible = false;
                    pct1.Visible = true;
                }

                if(escolhaUsuario == finalResult)
                {
                    MessageBox.Show("Resultado: " + finalResult + "\n\nVocê acertou!!");
                }
                else
                {
                    MessageBox.Show("Resultado: " + finalResult + "\n\nVocê errou!!");
                }

                btn1.Enabled = true;
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                escolhaUsuario = "cara";
            }
            else
            {
                escolhaUsuario = "coroa";
            }

            count = 0;
            btn1.Enabled = false;

            timer1.Start();
        }

        private void pct2_Click(object sender, EventArgs e)
        {

        }
    }
}
