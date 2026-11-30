namespace SIGOS.Forms
{
    partial class ConsultaClientes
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
            System.Windows.Forms.Button bPesquisaTodos;
            System.Windows.Forms.Button bPesquisar;
            System.Windows.Forms.Button bSair;
            this.tbPesquisaDoc = new System.Windows.Forms.TextBox();
            this.tbPesquisaTel = new System.Windows.Forms.TextBox();
            this.tbPesquisaNome = new System.Windows.Forms.TextBox();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblFormatacaoDoc = new System.Windows.Forms.Label();
            this.lblFormatacaoTel = new System.Windows.Forms.Label();
            this.lblFormatacaoNome = new System.Windows.Forms.Label();
            bPesquisaTodos = new System.Windows.Forms.Button();
            bPesquisar = new System.Windows.Forms.Button();
            bSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bPesquisaTodos
            // 
            bPesquisaTodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bPesquisaTodos.FlatAppearance.BorderSize = 0;
            bPesquisaTodos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisaTodos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisaTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bPesquisaTodos.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bPesquisaTodos.ForeColor = System.Drawing.Color.WhiteSmoke;
            bPesquisaTodos.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bPesquisaTodos.Location = new System.Drawing.Point(24, 526);
            bPesquisaTodos.Name = "bPesquisaTodos";
            bPesquisaTodos.Size = new System.Drawing.Size(237, 35);
            bPesquisaTodos.TabIndex = 7;
            bPesquisaTodos.Text = "Todos";
            bPesquisaTodos.UseVisualStyleBackColor = false;
            bPesquisaTodos.Click += new System.EventHandler(this.bPesquisaTodos_Click);
            // 
            // bPesquisar
            // 
            bPesquisar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bPesquisar.FlatAppearance.BorderSize = 0;
            bPesquisar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bPesquisar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bPesquisar.ForeColor = System.Drawing.Color.WhiteSmoke;
            bPesquisar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bPesquisar.Location = new System.Drawing.Point(319, 526);
            bPesquisar.Name = "bPesquisar";
            bPesquisar.Size = new System.Drawing.Size(237, 35);
            bPesquisar.TabIndex = 8;
            bPesquisar.Text = "Pesquisar";
            bPesquisar.UseVisualStyleBackColor = false;
            bPesquisar.Click += new System.EventHandler(this.bPesquisar_Click);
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
            bSair.Location = new System.Drawing.Point(176, 579);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(237, 35);
            bSair.TabIndex = 9;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // tbPesquisaDoc
            // 
            this.tbPesquisaDoc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbPesquisaDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbPesquisaDoc.Location = new System.Drawing.Point(214, 302);
            this.tbPesquisaDoc.Multiline = true;
            this.tbPesquisaDoc.Name = "tbPesquisaDoc";
            this.tbPesquisaDoc.Size = new System.Drawing.Size(342, 35);
            this.tbPesquisaDoc.TabIndex = 4;
            // 
            // tbPesquisaTel
            // 
            this.tbPesquisaTel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbPesquisaTel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbPesquisaTel.Location = new System.Drawing.Point(214, 384);
            this.tbPesquisaTel.Multiline = true;
            this.tbPesquisaTel.Name = "tbPesquisaTel";
            this.tbPesquisaTel.Size = new System.Drawing.Size(342, 35);
            this.tbPesquisaTel.TabIndex = 5;
            // 
            // tbPesquisaNome
            // 
            this.tbPesquisaNome.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbPesquisaNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbPesquisaNome.Location = new System.Drawing.Point(214, 460);
            this.tbPesquisaNome.Multiline = true;
            this.tbPesquisaNome.Name = "tbPesquisaNome";
            this.tbPesquisaNome.Size = new System.Drawing.Size(342, 35);
            this.tbPesquisaNome.TabIndex = 6;
            // 
            // lblDocumento
            // 
            this.lblDocumento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblDocumento.Location = new System.Drawing.Point(24, 302);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Size = new System.Drawing.Size(184, 35);
            this.lblDocumento.TabIndex = 11;
            this.lblDocumento.Text = "CPF/CNPJ";
            this.lblDocumento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTelefone
            // 
            this.lblTelefone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTelefone.Location = new System.Drawing.Point(24, 384);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(184, 35);
            this.lblTelefone.TabIndex = 12;
            this.lblTelefone.Text = "Telefone";
            this.lblTelefone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            this.lblNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblNome.Location = new System.Drawing.Point(24, 460);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(184, 35);
            this.lblNome.TabIndex = 13;
            this.lblNome.Text = "Nome";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(25, 160);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(464, 65);
            this.lblSubtitulo2.TabIndex = 17;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(22, 28);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(428, 146);
            this.lblTitulo2.TabIndex = 14;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
            // 
            // lblFormatacaoDoc
            // 
            this.lblFormatacaoDoc.AutoSize = true;
            this.lblFormatacaoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoDoc.Location = new System.Drawing.Point(210, 280);
            this.lblFormatacaoDoc.Name = "lblFormatacaoDoc";
            this.lblFormatacaoDoc.Size = new System.Drawing.Size(139, 19);
            this.lblFormatacaoDoc.TabIndex = 18;
            this.lblFormatacaoDoc.Text = "Apenas dígitos";
            // 
            // lblFormatacaoTel
            // 
            this.lblFormatacaoTel.AutoSize = true;
            this.lblFormatacaoTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoTel.Location = new System.Drawing.Point(210, 362);
            this.lblFormatacaoTel.Name = "lblFormatacaoTel";
            this.lblFormatacaoTel.Size = new System.Drawing.Size(290, 19);
            this.lblFormatacaoTel.TabIndex = 19;
            this.lblFormatacaoTel.Text = "DDD + Número (Apenas dígitos)";
            // 
            // lblFormatacaoNome
            // 
            this.lblFormatacaoNome.AutoSize = true;
            this.lblFormatacaoNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoNome.Location = new System.Drawing.Point(210, 438);
            this.lblFormatacaoNome.Name = "lblFormatacaoNome";
            this.lblFormatacaoNome.Size = new System.Drawing.Size(180, 19);
            this.lblFormatacaoNome.TabIndex = 20;
            this.lblFormatacaoNome.Text = "Nome + Sobrenome";
            // 
            // ConsultaClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(581, 703);
            this.Controls.Add(this.lblFormatacaoNome);
            this.Controls.Add(this.lblFormatacaoTel);
            this.Controls.Add(this.lblFormatacaoDoc);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(this.lblTitulo2);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblTelefone);
            this.Controls.Add(this.lblDocumento);
            this.Controls.Add(bSair);
            this.Controls.Add(bPesquisar);
            this.Controls.Add(bPesquisaTodos);
            this.Controls.Add(this.tbPesquisaNome);
            this.Controls.Add(this.tbPesquisaTel);
            this.Controls.Add(this.tbPesquisaDoc);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ConsultaClientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pesquisa de Clientes";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.ConsultaClientes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        public System.Windows.Forms.TextBox tbPesquisaDoc;
        public System.Windows.Forms.TextBox tbPesquisaTel;
        public System.Windows.Forms.TextBox tbPesquisaNome;
        private System.Windows.Forms.Label lblFormatacaoDoc;
        private System.Windows.Forms.Label lblFormatacaoTel;
        private System.Windows.Forms.Label lblFormatacaoNome;
    }
}