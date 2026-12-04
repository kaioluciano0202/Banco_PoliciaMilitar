namespace consultanobanco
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
            this.Btn_Buscar = new System.Windows.Forms.Button();
            this.Txt_Nome = new System.Windows.Forms.TextBox();
            this.Txt_Id = new System.Windows.Forms.TextBox();
            this.Lbl_Cliente = new System.Windows.Forms.Label();
            this.Lbl_Id = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.Txt_message = new System.Windows.Forms.TextBox();
            this.btn_message = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_Buscar
            // 
            this.Btn_Buscar.BackColor = System.Drawing.Color.Black;
            this.Btn_Buscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Buscar.FlatAppearance.BorderColor = System.Drawing.Color.AliceBlue;
            this.Btn_Buscar.FlatAppearance.BorderSize = 2;
            this.Btn_Buscar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Btn_Buscar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.Btn_Buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Buscar.ForeColor = System.Drawing.Color.AliceBlue;
            this.Btn_Buscar.Location = new System.Drawing.Point(569, 226);
            this.Btn_Buscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.Size = new System.Drawing.Size(75, 57);
            this.Btn_Buscar.TabIndex = 14;
            this.Btn_Buscar.Text = "Buscar";
            this.Btn_Buscar.UseVisualStyleBackColor = false;
            this.Btn_Buscar.Click += new System.EventHandler(this.Btn_Buscar_Click);
            // 
            // Txt_Nome
            // 
            this.Txt_Nome.Location = new System.Drawing.Point(341, 243);
            this.Txt_Nome.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Txt_Nome.Name = "Txt_Nome";
            this.Txt_Nome.Size = new System.Drawing.Size(210, 22);
            this.Txt_Nome.TabIndex = 13;
            // 
            // Txt_Id
            // 
            this.Txt_Id.Location = new System.Drawing.Point(364, 187);
            this.Txt_Id.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Txt_Id.Name = "Txt_Id";
            this.Txt_Id.Size = new System.Drawing.Size(161, 22);
            this.Txt_Id.TabIndex = 12;
            // 
            // Lbl_Cliente
            // 
            this.Lbl_Cliente.AutoSize = true;
            this.Lbl_Cliente.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.Lbl_Cliente.Location = new System.Drawing.Point(260, 249);
            this.Lbl_Cliente.Name = "Lbl_Cliente";
            this.Lbl_Cliente.Size = new System.Drawing.Size(66, 16);
            this.Lbl_Cliente.TabIndex = 11;
            this.Lbl_Cliente.Text = "CLIENTE:";
            // 
            // Lbl_Id
            // 
            this.Lbl_Id.AutoSize = true;
            this.Lbl_Id.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Lbl_Id.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.Lbl_Id.Location = new System.Drawing.Point(332, 193);
            this.Lbl_Id.Name = "Lbl_Id";
            this.Lbl_Id.Size = new System.Drawing.Size(26, 16);
            this.Lbl_Id.TabIndex = 10;
            this.Lbl_Id.Text = "ID :";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Error;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Bem vindo ao COPOMPMSP";
            this.notifyIcon1.Visible = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label1.Location = new System.Drawing.Point(377, 378);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "Digite Uma Mensagem ";
            // 
            // Txt_message
            // 
            this.Txt_message.Location = new System.Drawing.Point(286, 408);
            this.Txt_message.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Txt_message.Name = "Txt_message";
            this.Txt_message.Size = new System.Drawing.Size(333, 22);
            this.Txt_message.TabIndex = 16;
            // 
            // btn_message
            // 
            this.btn_message.BackColor = System.Drawing.Color.Black;
            this.btn_message.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_message.FlatAppearance.BorderColor = System.Drawing.Color.AliceBlue;
            this.btn_message.FlatAppearance.BorderSize = 2;
            this.btn_message.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_message.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btn_message.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_message.ForeColor = System.Drawing.Color.AliceBlue;
            this.btn_message.Location = new System.Drawing.Point(400, 455);
            this.btn_message.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_message.Name = "btn_message";
            this.btn_message.Size = new System.Drawing.Size(101, 57);
            this.btn_message.TabIndex = 17;
            this.btn_message.Text = "Mensagem ";
            this.btn_message.UseVisualStyleBackColor = false;
            this.btn_message.Click += new System.EventHandler(this.btn_message_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(341, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(184, 133);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(899, 540);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_message);
            this.Controls.Add(this.Txt_message);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Btn_Buscar);
            this.Controls.Add(this.Txt_Nome);
            this.Controls.Add(this.Txt_Id);
            this.Controls.Add(this.Lbl_Cliente);
            this.Controls.Add(this.Lbl_Id);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ConsultanoBanco";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_Buscar;
        private System.Windows.Forms.TextBox Txt_Nome;
        private System.Windows.Forms.TextBox Txt_Id;
        private System.Windows.Forms.Label Lbl_Cliente;
        private System.Windows.Forms.Label Lbl_Id;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Txt_message;
        private System.Windows.Forms.Button btn_message;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

