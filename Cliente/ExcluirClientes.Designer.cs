namespace SIGOS.Forms
{
    partial class ExcluirClientes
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
            System.Windows.Forms.Button bExcluir;
            this.lblIdCliente = new System.Windows.Forms.Label();
            this.tbIdCliente = new System.Windows.Forms.TextBox();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblFormatacaoDoc = new System.Windows.Forms.Label();
            bSair = new System.Windows.Forms.Button();
            bExcluir = new System.Windows.Forms.Button();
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
            bSair.Location = new System.Drawing.Point(320, 421);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(237, 35);
            bSair.TabIndex = 55;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // bExcluir
            // 
            bExcluir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bExcluir.FlatAppearance.BorderSize = 0;
            bExcluir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bExcluir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bExcluir.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bExcluir.ForeColor = System.Drawing.Color.WhiteSmoke;
            bExcluir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bExcluir.Location = new System.Drawing.Point(25, 421);
            bExcluir.Name = "bExcluir";
            bExcluir.Size = new System.Drawing.Size(237, 35);
            bExcluir.TabIndex = 54;
            bExcluir.Text = "Excluir";
            bExcluir.UseVisualStyleBackColor = false;
            bExcluir.Click += new System.EventHandler(this.bExcluir_Click);
            // 
            // lblIdCliente
            // 
            this.lblIdCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblIdCliente.ForeColor = System.Drawing.Color.White;
            this.lblIdCliente.Location = new System.Drawing.Point(25, 359);
            this.lblIdCliente.Name = "lblIdCliente";
            this.lblIdCliente.Size = new System.Drawing.Size(184, 35);
            this.lblIdCliente.TabIndex = 57;
            this.lblIdCliente.Text = "ID do Cliente";
            this.lblIdCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbIdCliente
            // 
            this.tbIdCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbIdCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tbIdCliente.ForeColor = System.Drawing.Color.Black;
            this.tbIdCliente.Location = new System.Drawing.Point(215, 359);
            this.tbIdCliente.Multiline = true;
            this.tbIdCliente.Name = "tbIdCliente";
            this.tbIdCliente.Size = new System.Drawing.Size(342, 35);
            this.tbIdCliente.TabIndex = 56;
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(26, 160);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(464, 65);
            this.lblSubtitulo2.TabIndex = 47;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(23, 28);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(439, 142);
            this.lblTitulo2.TabIndex = 44;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
            // 
            // lblFormatacaoDoc
            // 
            this.lblFormatacaoDoc.AutoSize = true;
            this.lblFormatacaoDoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoDoc.Location = new System.Drawing.Point(211, 337);
            this.lblFormatacaoDoc.Name = "lblFormatacaoDoc";
            this.lblFormatacaoDoc.Size = new System.Drawing.Size(139, 19);
            this.lblFormatacaoDoc.TabIndex = 58;
            this.lblFormatacaoDoc.Text = "Apenas dígitos";
            // 
            // ExcluirClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(580, 540);
            this.Controls.Add(this.lblFormatacaoDoc);
            this.Controls.Add(this.lblIdCliente);
            this.Controls.Add(this.tbIdCliente);
            this.Controls.Add(bSair);
            this.Controls.Add(bExcluir);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(this.lblTitulo2);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ExcluirClientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exclusão de Clientes";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.ExcluirClientes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblFormatacaoDoc;
        public System.Windows.Forms.TextBox tbIdCliente;
        public System.Windows.Forms.Label lblIdCliente;
    }
}