namespace lançamento_obliquo
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblX = new System.Windows.Forms.Label();
            this.txtVelocidadeX = new System.Windows.Forms.TextBox();
            this.txtVelocidadeY = new System.Windows.Forms.TextBox();
            this.lblY = new System.Windows.Forms.Label();
            this.btnLancar = new System.Windows.Forms.Button();
            this.pctJogador = new System.Windows.Forms.PictureBox();
            this.pctBall = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pctJogador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBall)).BeginInit();
            this.SuspendLayout();
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblX.Location = new System.Drawing.Point(40, 22);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(44, 33);
            this.lblX.TabIndex = 0;
            this.lblX.Text = "X:";
            // 
            // txtVelocidadeX
            // 
            this.txtVelocidadeX.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVelocidadeX.Location = new System.Drawing.Point(90, 22);
            this.txtVelocidadeX.Name = "txtVelocidadeX";
            this.txtVelocidadeX.Size = new System.Drawing.Size(100, 39);
            this.txtVelocidadeX.TabIndex = 1;
            this.txtVelocidadeX.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVelocidadeX_KeyPress);
            // 
            // txtVelocidadeY
            // 
            this.txtVelocidadeY.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVelocidadeY.Location = new System.Drawing.Point(90, 78);
            this.txtVelocidadeY.Name = "txtVelocidadeY";
            this.txtVelocidadeY.Size = new System.Drawing.Size(100, 39);
            this.txtVelocidadeY.TabIndex = 3;
            this.txtVelocidadeY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVelocidadeY_KeyPress);
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblY.Location = new System.Drawing.Point(40, 78);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(41, 33);
            this.lblY.TabIndex = 2;
            this.lblY.Text = "Y:";
            // 
            // btnLancar
            // 
            this.btnLancar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLancar.Location = new System.Drawing.Point(30, 407);
            this.btnLancar.Name = "btnLancar";
            this.btnLancar.Size = new System.Drawing.Size(100, 31);
            this.btnLancar.TabIndex = 4;
            this.btnLancar.Text = "Lançar";
            this.btnLancar.UseVisualStyleBackColor = true;
            this.btnLancar.Click += new System.EventHandler(this.btnLancar_Click);
            // 
            // pctJogador
            // 
            this.pctJogador.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pctJogador.BackgroundImage")));
            this.pctJogador.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pctJogador.Location = new System.Drawing.Point(12, 217);
            this.pctJogador.Name = "pctJogador";
            this.pctJogador.Size = new System.Drawing.Size(137, 184);
            this.pctJogador.TabIndex = 5;
            this.pctJogador.TabStop = false;
            // 
            // pctBall
            // 
            this.pctBall.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pctBall.BackgroundImage")));
            this.pctBall.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pctBall.Location = new System.Drawing.Point(99, 217);
            this.pctBall.Name = "pctBall";
            this.pctBall.Size = new System.Drawing.Size(50, 50);
            this.pctBall.TabIndex = 6;
            this.pctBall.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pctBall);
            this.Controls.Add(this.pctJogador);
            this.Controls.Add(this.btnLancar);
            this.Controls.Add(this.txtVelocidadeY);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.txtVelocidadeX);
            this.Controls.Add(this.lblX);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pctJogador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBall)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.TextBox txtVelocidadeX;
        private System.Windows.Forms.TextBox txtVelocidadeY;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Button btnLancar;
        private System.Windows.Forms.PictureBox pctJogador;
        private System.Windows.Forms.PictureBox pctBall;
        private System.Windows.Forms.Timer timer1;
    }
}

