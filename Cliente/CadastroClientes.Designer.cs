namespace SIGOS.Forms
{
    partial class CadastroClientes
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
            System.Windows.Forms.Button bCadastrar;
            System.Windows.Forms.Button bSair;
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.tbCadastroNome = new System.Windows.Forms.TextBox();
            this.tbCadastroTel = new System.Windows.Forms.TextBox();
            this.tbCadastroDoc = new System.Windows.Forms.TextBox();
            this.lblFormatacaoDoc = new System.Windows.Forms.Label();
            this.lblFormatacaoTel = new System.Windows.Forms.Label();
            this.lblFormatacaoNome = new System.Windows.Forms.Label();
            bCadastrar = new System.Windows.Forms.Button();
            bSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bCadastrar
            // 
            bCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bCadastrar.FlatAppearance.BorderSize = 0;
            bCadastrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bCadastrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bCadastrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bCadastrar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bCadastrar.ForeColor = System.Drawing.Color.WhiteSmoke;
            bCadastrar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bCadastrar.Location = new System.Drawing.Point(24, 525);
            bCadastrar.Name = "bCadastrar";
            bCadastrar.Size = new System.Drawing.Size(237, 35);
            bCadastrar.TabIndex = 28;
            bCadastrar.Text = "Cadastrar";
            bCadastrar.UseVisualStyleBackColor = false;
            bCadastrar.Click += new System.EventHandler(this.bCadastrar_Click);
            // 
            // bSair
            // 
            bSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bSair.FlatAppearance.BorderSize = 0;
            bSair.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bSair.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bSair.ForeColor = System.Drawing.Color.WhiteSmoke;
            bSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bSair.Location = new System.Drawing.Point(319, 525);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(237, 35);
            bSair.TabIndex = 29;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(25, 160);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(464, 65);
            this.lblSubtitulo2.TabIndex = 21;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(22, 28);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(423, 159);
            this.lblTitulo2.TabIndex = 18;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância\r\n";
            // 
            // lblNome
            // 
            this.lblNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblNome.ForeColor = System.Drawing.Color.White;
            this.lblNome.Location = new System.Drawing.Point(24, 460);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(184, 35);
            this.lblNome.TabIndex = 27;
            this.lblNome.Text = "Nome";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTelefone
            // 
            this.lblTelefone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTelefone.ForeColor = System.Drawing.Color.White;
            this.lblTelefone.Location = new System.Drawing.Point(24, 384);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(184, 35);
            this.lblTelefone.TabIndex = 26;
            this.lblTelefone.Text = "Telefone";
            this.lblTelefone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDocumento
            // 
            this.lblDocumento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblDocumento.ForeColor = System.Drawing.Color.White;
            this.lblDocumento.Location = new System.Drawing.Point(24, 302);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Size = new System.Drawing.Size(184, 35);
            this.lblDocumento.TabIndex = 25;
            this.lblDocumento.Text = "CPF/CNPJ";
            this.lblDocumento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbCadastroNome
            // 
            this.tbCadastroNome.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCadastroNome.ForeColor = System.Drawing.Color.Black;
            this.tbCadastroNome.Location = new System.Drawing.Point(214, 460);
            this.tbCadastroNome.Multiline = true;
            this.tbCadastroNome.Name = "tbCadastroNome";
            this.tbCadastroNome.Size = new System.Drawing.Size(342, 35);
            this.tbCadastroNome.TabIndex = 24;
            // 
            // tbCadastroTel
            // 
            this.tbCadastroTel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCadastroTel.ForeColor = System.Drawing.Color.Black;
            this.tbCadastroTel.Location = new System.Drawing.Point(214, 384);
            this.tbCadastroTel.Multiline = true;
            this.tbCadastroTel.Name = "tbCadastroTel";
            this.tbCadastroTel.Size = new System.Drawing.Size(342, 35);
            this.tbCadastroTel.TabIndex = 23;
            // 
            // tbCadastroDoc
            // 
            this.tbCadastroDoc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbCadastroDoc.ForeColor = System.Drawing.Color.Black;
            this.tbCadastroDoc.Location = new System.Drawing.Point(214, 302);
            this.tbCadastroDoc.Multiline = true;
            this.tbCadastroDoc.Name = "tbCadastroDoc";
            this.tbCadastroDoc.Size = new System.Drawing.Size(342, 35);
            this.tbCadastroDoc.TabIndex = 22;
            // 
            // lblFormatacaoDoc
            // 
            this.lblFormatacaoDoc.AutoSize = true;
            this.lblFormatacaoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoDoc.Location = new System.Drawing.Point(210, 280);
            this.lblFormatacaoDoc.Name = "lblFormatacaoDoc";
            this.lblFormatacaoDoc.Size = new System.Drawing.Size(139, 19);
            this.lblFormatacaoDoc.TabIndex = 30;
            this.lblFormatacaoDoc.Text = "Apenas dígitos";
            // 
            // lblFormatacaoTel
            // 
            this.lblFormatacaoTel.AutoSize = true;
            this.lblFormatacaoTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoTel.Location = new System.Drawing.Point(210, 362);
            this.lblFormatacaoTel.Name = "lblFormatacaoTel";
            this.lblFormatacaoTel.Size = new System.Drawing.Size(290, 19);
            this.lblFormatacaoTel.TabIndex = 31;
            this.lblFormatacaoTel.Text = "DDD + Número (Apenas dígitos)";
            // 
            // lblFormatacaoNome
            // 
            this.lblFormatacaoNome.AutoSize = true;
            this.lblFormatacaoNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoNome.Location = new System.Drawing.Point(210, 438);
            this.lblFormatacaoNome.Name = "lblFormatacaoNome";
            this.lblFormatacaoNome.Size = new System.Drawing.Size(180, 19);
            this.lblFormatacaoNome.TabIndex = 32;
            this.lblFormatacaoNome.Text = "Nome + Sobrenome";
            // 
            // CadastroClientes
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(581, 703);
            this.Controls.Add(this.lblFormatacaoNome);
            this.Controls.Add(this.lblFormatacaoTel);
            this.Controls.Add(this.lblFormatacaoDoc);
            this.Controls.Add(bSair);
            this.Controls.Add(bCadastrar);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblTelefone);
            this.Controls.Add(this.lblDocumento);
            this.Controls.Add(this.tbCadastroNome);
            this.Controls.Add(this.tbCadastroTel);
            this.Controls.Add(this.tbCadastroDoc);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(this.lblTitulo2);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CadastroClientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Clientes";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.CadastroClientes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblDocumento;
        public System.Windows.Forms.TextBox tbCadastroNome;
        public System.Windows.Forms.TextBox tbCadastroTel;
        public System.Windows.Forms.TextBox tbCadastroDoc;
        private System.Windows.Forms.Label lblFormatacaoDoc;
        private System.Windows.Forms.Label lblFormatacaoTel;
        private System.Windows.Forms.Label lblFormatacaoNome;
    }
}