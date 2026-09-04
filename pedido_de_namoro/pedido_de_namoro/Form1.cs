using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pedido_de_namoro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Eu sabia que você diria sim! 💖", "Resposta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNo_MouseHover(object sender, EventArgs e)
        {
            Random rdn = new Random();

            int x = rdn.Next(0, this.ClientSize.Width - btnNo.Width);
            int y = rdn.Next(0, this.ClientSize.Height - btnNo.Height);

            btnNo.Location = new Point(x, y);
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Não seja tímido(a)! Eu sei que você quer dizer sim! 💖", "Resposta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
