namespace SIGOS.Forms
{
    partial class TelaLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaLogin));
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pbTelaInicial = new System.Windows.Forms.PictureBox();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.Divisoria = new System.Windows.Forms.SplitContainer();
            this.bSair = new System.Windows.Forms.Button();
            this.bAcessar = new System.Windows.Forms.Button();
            this.tbSenha = new System.Windows.Forms.TextBox();
            this.tbLogin = new System.Windows.Forms.TextBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbTelaInicial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).BeginInit();
            this.Divisoria.Panel1.SuspendLayout();
            this.Divisoria.Panel2.SuspendLayout();
            this.Divisoria.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(269, 562);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo.Size = new System.Drawing.Size(214, 46);
            this.lblSubtitulo.TabIndex = 3;
            this.lblSubtitulo.Text = "Organização que gera resultados.";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbTelaInicial
            // 
            this.pbTelaInicial.Image = ((System.Drawing.Image)(resources.GetObject("pbTelaInicial.Image")));
            this.pbTelaInicial.Location = new System.Drawing.Point(89, 156);
            this.pbTelaInicial.Name = "pbTelaInicial";
            this.pbTelaInicial.Size = new System.Drawing.Size(567, 306);
            this.pbTelaInicial.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTelaInicial.TabIndex = 0;
            this.pbTelaInicial.TabStop = false;
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(22, 156);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(464, 65);
            this.lblSubtitulo2.TabIndex = 9;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(19, 24);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(435, 141);
            this.lblTitulo2.TabIndex = 4;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Lucida Bright", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.lblTitulo.Location = new System.Drawing.Point(239, 481);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(272, 91);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "SIGOS";
            // 
            // Divisoria
            // 
            this.Divisoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.Divisoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Divisoria.IsSplitterFixed = true;
            this.Divisoria.Location = new System.Drawing.Point(0, 0);
            this.Divisoria.Name = "Divisoria";
            // 
            // Divisoria.Panel1
            // 
            this.Divisoria.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.Divisoria.Panel1.Controls.Add(this.bSair);
            this.Divisoria.Panel1.Controls.Add(this.bAcessar);
            this.Divisoria.Panel1.Controls.Add(this.tbSenha);
            this.Divisoria.Panel1.Controls.Add(this.tbLogin);
            this.Divisoria.Panel1.Controls.Add(this.lblSenha);
            this.Divisoria.Panel1.Controls.Add(this.lblLogin);
            this.Divisoria.Panel1.Controls.Add(this.lblSubtitulo2);
            this.Divisoria.Panel1.Controls.Add(this.lblTitulo2);
            this.Divisoria.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Divisoria.Panel1MinSize = 100;
            // 
            // Divisoria.Panel2
            // 
            this.Divisoria.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(230)))), ((int)(((byte)(227)))));
            this.Divisoria.Panel2.Controls.Add(this.lblSubtitulo);
            this.Divisoria.Panel2.Controls.Add(this.lblTitulo);
            this.Divisoria.Panel2.Controls.Add(this.pbTelaInicial);
            this.Divisoria.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Divisoria.Size = new System.Drawing.Size(1247, 743);
            this.Divisoria.SplitterDistance = 525;
            this.Divisoria.SplitterWidth = 1;
            this.Divisoria.TabIndex = 3;
            // 
            // bSair
            // 
            this.bSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.bSair.FlatAppearance.BorderSize = 0;
            this.bSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bSair.Font = new System.Drawing.Font("Lucida Bright", 16.2F);
            this.bSair.ForeColor = System.Drawing.Color.White;
            this.bSair.Location = new System.Drawing.Point(289, 625);
            this.bSair.Name = "bSair";
            this.bSair.Size = new System.Drawing.Size(161, 50);
            this.bSair.TabIndex = 15;
            this.bSair.Text = "Sair";
            this.bSair.UseVisualStyleBackColor = false;
            this.bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // bAcessar
            // 
            this.bAcessar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.bAcessar.FlatAppearance.BorderSize = 0;
            this.bAcessar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bAcessar.Font = new System.Drawing.Font("Lucida Bright", 16.2F);
            this.bAcessar.ForeColor = System.Drawing.Color.White;
            this.bAcessar.Location = new System.Drawing.Point(68, 625);
            this.bAcessar.Name = "bAcessar";
            this.bAcessar.Size = new System.Drawing.Size(161, 50);
            this.bAcessar.TabIndex = 14;
            this.bAcessar.Text = "Acessar";
            this.bAcessar.UseVisualStyleBackColor = false;
            this.bAcessar.Click += new System.EventHandler(this.bAcessar_Click);
            // 
            // tbSenha
            // 
            this.tbSenha.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbSenha.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbSenha.Location = new System.Drawing.Point(148, 500);
            this.tbSenha.Multiline = true;
            this.tbSenha.Name = "tbSenha";
            this.tbSenha.PasswordChar = '*';
            this.tbSenha.Size = new System.Drawing.Size(357, 48);
            this.tbSenha.TabIndex = 13;
            // 
            // tbLogin
            // 
            this.tbLogin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbLogin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLogin.Location = new System.Drawing.Point(148, 428);
            this.tbLogin.Multiline = true;
            this.tbLogin.Name = "tbLogin";
            this.tbLogin.Size = new System.Drawing.Size(357, 48);
            this.tbLogin.TabIndex = 12;
            // 
            // lblSenha
            // 
            this.lblSenha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblSenha.Font = new System.Drawing.Font("Lucida Bright", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenha.ForeColor = System.Drawing.Color.White;
            this.lblSenha.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblSenha.Location = new System.Drawing.Point(21, 500);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(112, 48);
            this.lblSenha.TabIndex = 11;
            this.lblSenha.Text = "Senha:";
            this.lblSenha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLogin
            // 
            this.lblLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblLogin.Font = new System.Drawing.Font("Lucida Bright", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.ForeColor = System.Drawing.Color.White;
            this.lblLogin.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblLogin.Location = new System.Drawing.Point(21, 428);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(112, 48);
            this.lblLogin.TabIndex = 10;
            this.lblLogin.Text = "Login:";
            this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TelaLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1247, 743);
            this.Controls.Add(this.Divisoria);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "TelaLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIGOS – Sistema Integrado de Gestão de Ordem de Serviço";
            this.Load += new System.EventHandler(this.TelaLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbTelaInicial)).EndInit();
            this.Divisoria.Panel1.ResumeLayout(false);
            this.Divisoria.Panel1.PerformLayout();
            this.Divisoria.Panel2.ResumeLayout(false);
            this.Divisoria.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).EndInit();
            this.Divisoria.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.PictureBox pbTelaInicial;
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.SplitContainer Divisoria;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox tbLogin;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.TextBox tbSenha;
        private System.Windows.Forms.Button bSair;
        private System.Windows.Forms.Button bAcessar;
    }
}