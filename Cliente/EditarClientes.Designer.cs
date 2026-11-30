namespace SIGOS.Forms
{
    partial class EditarClientes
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
            System.Windows.Forms.Button bSair;
            System.Windows.Forms.Button bEditar;
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.tbEditarNome = new System.Windows.Forms.TextBox();
            this.tbEditarTel = new System.Windows.Forms.TextBox();
            this.tbEditarDoc = new System.Windows.Forms.TextBox();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblIdCliente = new System.Windows.Forms.Label();
            this.tbIdCliente = new System.Windows.Forms.TextBox();
            this.lblInfoIdCliente = new System.Windows.Forms.Label();
            this.lblAlterarCliente = new System.Windows.Forms.Label();
            this.lblFormatacaoDoc = new System.Windows.Forms.Label();
            this.lblFormatacaoTel = new System.Windows.Forms.Label();
            this.lblFormatacaoNome = new System.Windows.Forms.Label();
            bSair = new System.Windows.Forms.Button();
            bEditar = new System.Windows.Forms.Button();
            this.SuspendLayout();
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
            bSair.Location = new System.Drawing.Point(319, 581);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(237, 35);
            bSair.TabIndex = 41;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // bEditar
            // 
            bEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bEditar.FlatAppearance.BorderSize = 0;
            bEditar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEditar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bEditar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bEditar.ForeColor = System.Drawing.Color.WhiteSmoke;
            bEditar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bEditar.Location = new System.Drawing.Point(24, 581);
            bEditar.Name = "bEditar";
            bEditar.Size = new System.Drawing.Size(237, 35);
            bEditar.TabIndex = 40;
            bEditar.Text = "Editar";
            bEditar.UseVisualStyleBackColor = false;
            bEditar.Click += new System.EventHandler(this.bEditar_Click);
            // 
            // lblNome
            // 
            this.lblNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblNome.ForeColor = System.Drawing.Color.White;
            this.lblNome.Location = new System.Drawing.Point(24, 516);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(184, 35);
            this.lblNome.TabIndex = 39;
            this.lblNome.Text = "Nome";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTelefone
            // 
            this.lblTelefone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTelefone.ForeColor = System.Drawing.Color.White;
            this.lblTelefone.Location = new System.Drawing.Point(24, 440);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(184, 35);
            this.lblTelefone.TabIndex = 38;
            this.lblTelefone.Text = "Telefone";
            this.lblTelefone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDocumento
            // 
            this.lblDocumento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblDocumento.ForeColor = System.Drawing.Color.White;
            this.lblDocumento.Location = new System.Drawing.Point(24, 367);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Size = new System.Drawing.Size(184, 35);
            this.lblDocumento.TabIndex = 37;
            this.lblDocumento.Text = "CPF/CNPJ";
            this.lblDocumento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbEditarNome
            // 
            this.tbEditarNome.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbEditarNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbEditarNome.ForeColor = System.Drawing.Color.Black;
            this.tbEditarNome.Location = new System.Drawing.Point(214, 516);
            this.tbEditarNome.Multiline = true;
            this.tbEditarNome.Name = "tbEditarNome";
            this.tbEditarNome.Size = new System.Drawing.Size(342, 35);
            this.tbEditarNome.TabIndex = 36;
            // 
            // tbEditarTel
            // 
            this.tbEditarTel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbEditarTel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbEditarTel.ForeColor = System.Drawing.Color.Black;
            this.tbEditarTel.Location = new System.Drawing.Point(214, 440);
            this.tbEditarTel.Multiline = true;
            this.tbEditarTel.Name = "tbEditarTel";
            this.tbEditarTel.Size = new System.Drawing.Size(342, 35);
            this.tbEditarTel.TabIndex = 35;
            // 
            // tbEditarDoc
            // 
            this.tbEditarDoc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbEditarDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbEditarDoc.ForeColor = System.Drawing.Color.Black;
            this.tbEditarDoc.Location = new System.Drawing.Point(214, 367);
            this.tbEditarDoc.Multiline = true;
            this.tbEditarDoc.Name = "tbEditarDoc";
            this.tbEditarDoc.Size = new System.Drawing.Size(342, 35);
            this.tbEditarDoc.TabIndex = 34;
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(25, 160);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(464, 65);
            this.lblSubtitulo2.TabIndex = 33;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(22, 28);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(504, 147);
            this.lblTitulo2.TabIndex = 30;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
            // 
            // lblIdCliente
            // 
            this.lblIdCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblIdCliente.ForeColor = System.Drawing.Color.White;
            this.lblIdCliente.Location = new System.Drawing.Point(24, 262);
            this.lblIdCliente.Name = "lblIdCliente";
            this.lblIdCliente.Size = new System.Drawing.Size(184, 35);
            this.lblIdCliente.TabIndex = 43;
            this.lblIdCliente.Text = "ID Cliente";
            this.lblIdCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbIdCliente
            // 
            this.tbIdCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbIdCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbIdCliente.ForeColor = System.Drawing.Color.Black;
            this.tbIdCliente.Location = new System.Drawing.Point(214, 262);
            this.tbIdCliente.Multiline = true;
            this.tbIdCliente.Name = "tbIdCliente";
            this.tbIdCliente.Size = new System.Drawing.Size(342, 35);
            this.tbIdCliente.TabIndex = 42;
            // 
            // lblInfoIdCliente
            // 
            this.lblInfoIdCliente.AutoSize = true;
            this.lblInfoIdCliente.Font = new System.Drawing.Font("Lucida Bright", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoIdCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblInfoIdCliente.Location = new System.Drawing.Point(24, 236);
            this.lblInfoIdCliente.Name = "lblInfoIdCliente";
            this.lblInfoIdCliente.Size = new System.Drawing.Size(291, 23);
            this.lblInfoIdCliente.TabIndex = 44;
            this.lblInfoIdCliente.Text = "INFORME O ID DO CLIENTE:";
            // 
            // lblAlterarCliente
            // 
            this.lblAlterarCliente.AutoSize = true;
            this.lblAlterarCliente.Font = new System.Drawing.Font("Lucida Bright", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlterarCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblAlterarCliente.Location = new System.Drawing.Point(24, 341);
            this.lblAlterarCliente.Name = "lblAlterarCliente";
            this.lblAlterarCliente.Size = new System.Drawing.Size(111, 23);
            this.lblAlterarCliente.TabIndex = 45;
            this.lblAlterarCliente.Text = "ALTERAR:";
            // 
            // lblFormatacaoDoc
            // 
            this.lblFormatacaoDoc.AutoSize = true;
            this.lblFormatacaoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoDoc.Location = new System.Drawing.Point(210, 341);
            this.lblFormatacaoDoc.Name = "lblFormatacaoDoc";
            this.lblFormatacaoDoc.Size = new System.Drawing.Size(139, 19);
            this.lblFormatacaoDoc.TabIndex = 46;
            this.lblFormatacaoDoc.Text = "Apenas dígitos";
            // 
            // lblFormatacaoTel
            // 
            this.lblFormatacaoTel.AutoSize = true;
            this.lblFormatacaoTel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoTel.Location = new System.Drawing.Point(210, 418);
            this.lblFormatacaoTel.Name = "lblFormatacaoTel";
            this.lblFormatacaoTel.Size = new System.Drawing.Size(290, 19);
            this.lblFormatacaoTel.TabIndex = 47;
            this.lblFormatacaoTel.Text = "DDD + Número (Apenas dígitos)";
            // 
            // lblFormatacaoNome
            // 
            this.lblFormatacaoNome.AutoSize = true;
            this.lblFormatacaoNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoNome.Location = new System.Drawing.Point(210, 494);
            this.lblFormatacaoNome.Name = "lblFormatacaoNome";
            this.lblFormatacaoNome.Size = new System.Drawing.Size(180, 19);
            this.lblFormatacaoNome.TabIndex = 48;
            this.lblFormatacaoNome.Text = "Nome + Sobrenome";
            // 
            // EditarClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(581, 703);
            this.Controls.Add(this.lblFormatacaoNome);
            this.Controls.Add(this.lblFormatacaoTel);
            this.Controls.Add(this.lblFormatacaoDoc);
            this.Controls.Add(this.lblAlterarCliente);
            this.Controls.Add(this.lblInfoIdCliente);
            this.Controls.Add(this.lblIdCliente);
            this.Controls.Add(this.tbIdCliente);
            this.Controls.Add(bSair);
            this.Controls.Add(bEditar);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblTelefone);
            this.Controls.Add(this.lblDocumento);
            this.Controls.Add(this.tbEditarNome);
            this.Controls.Add(this.tbEditarTel);
            this.Controls.Add(this.tbEditarDoc);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(this.lblTitulo2);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "EditarClientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edição de Clientes";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.EditarClientes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblIdCliente;
        private System.Windows.Forms.Label lblInfoIdCliente;
        private System.Windows.Forms.Label lblAlterarCliente;
        private System.Windows.Forms.Label lblFormatacaoDoc;
        private System.Windows.Forms.Label lblFormatacaoTel;
        private System.Windows.Forms.Label lblFormatacaoNome;
        public System.Windows.Forms.TextBox tbEditarNome;
        public System.Windows.Forms.TextBox tbEditarTel;
        public System.Windows.Forms.TextBox tbEditarDoc;
        public System.Windows.Forms.TextBox tbIdCliente;
    }
}