namespace SIGOS.Forms
{
    partial class Clientes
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
            System.Windows.Forms.Button bEditar;
            System.Windows.Forms.Button bCadastrar;
            System.Windows.Forms.Button bPesquisar;
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.Divisoria = new System.Windows.Forms.SplitContainer();
            this.gvClientes = new System.Windows.Forms.DataGridView();
            bSair = new System.Windows.Forms.Button();
            bExcluir = new System.Windows.Forms.Button();
            bEditar = new System.Windows.Forms.Button();
            bCadastrar = new System.Windows.Forms.Button();
            bPesquisar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).BeginInit();
            this.Divisoria.Panel1.SuspendLayout();
            this.Divisoria.Panel2.SuspendLayout();
            this.Divisoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvClientes)).BeginInit();
            this.SuspendLayout();
            // 
            // bSair
            // 
            bSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bSair.FlatAppearance.BorderSize = 0;
            bSair.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bSair.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bSair.ForeColor = System.Drawing.Color.White;
            bSair.Location = new System.Drawing.Point(260, 602);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(149, 47);
            bSair.TabIndex = 6;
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
            bExcluir.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bExcluir.ForeColor = System.Drawing.Color.White;
            bExcluir.Location = new System.Drawing.Point(415, 437);
            bExcluir.Name = "bExcluir";
            bExcluir.Size = new System.Drawing.Size(149, 107);
            bExcluir.TabIndex = 2;
            bExcluir.Text = "Excluir";
            bExcluir.UseVisualStyleBackColor = false;
            bExcluir.Click += new System.EventHandler(this.bExcluir_Click);
            // 
            // bEditar
            // 
            bEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bEditar.FlatAppearance.BorderSize = 0;
            bEditar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEditar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bEditar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bEditar.ForeColor = System.Drawing.Color.White;
            bEditar.Location = new System.Drawing.Point(260, 437);
            bEditar.Name = "bEditar";
            bEditar.Size = new System.Drawing.Size(149, 107);
            bEditar.TabIndex = 1;
            bEditar.Text = "Editar";
            bEditar.UseVisualStyleBackColor = false;
            bEditar.Click += new System.EventHandler(this.bEditar_Click);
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
            bCadastrar.Location = new System.Drawing.Point(105, 437);
            bCadastrar.Name = "bCadastrar";
            bCadastrar.Size = new System.Drawing.Size(149, 107);
            bCadastrar.TabIndex = 0;
            bCadastrar.Text = "Cadastrar";
            bCadastrar.UseVisualStyleBackColor = false;
            bCadastrar.Click += new System.EventHandler(this.bCadastrar_Click);
            // 
            // bPesquisar
            // 
            bPesquisar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bPesquisar.FlatAppearance.BorderSize = 0;
            bPesquisar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bPesquisar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bPesquisar.ForeColor = System.Drawing.Color.White;
            bPesquisar.Location = new System.Drawing.Point(105, 324);
            bPesquisar.Name = "bPesquisar";
            bPesquisar.Size = new System.Drawing.Size(461, 107);
            bPesquisar.TabIndex = 10;
            bPesquisar.Text = "Pesquisar";
            bPesquisar.UseVisualStyleBackColor = false;
            bPesquisar.Click += new System.EventHandler(this.bPesquisar_Click);
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(102, 167);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(500, 65);
            this.lblSubtitulo2.TabIndex = 9;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(97, 84);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(519, 97);
            this.lblTitulo2.TabIndex = 4;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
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
            this.Divisoria.Panel1.Controls.Add(bPesquisar);
            this.Divisoria.Panel1.Controls.Add(this.lblSubtitulo2);
            this.Divisoria.Panel1.Controls.Add(this.lblTitulo2);
            this.Divisoria.Panel1.Controls.Add(bSair);
            this.Divisoria.Panel1.Controls.Add(bExcluir);
            this.Divisoria.Panel1.Controls.Add(bEditar);
            this.Divisoria.Panel1.Controls.Add(bCadastrar);
            // 
            // Divisoria.Panel2
            // 
            this.Divisoria.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(230)))), ((int)(((byte)(227)))));
            this.Divisoria.Panel2.Controls.Add(this.gvClientes);
            this.Divisoria.Size = new System.Drawing.Size(1590, 750);
            this.Divisoria.SplitterDistance = 663;
            this.Divisoria.SplitterWidth = 1;
            this.Divisoria.TabIndex = 3;
            // 
            // gvClientes
            // 
            this.gvClientes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gvClientes.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.gvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvClientes.Location = new System.Drawing.Point(15, 42);
            this.gvClientes.Name = "gvClientes";
            this.gvClientes.RowHeadersWidth = 51;
            this.gvClientes.RowTemplate.Height = 24;
            this.gvClientes.Size = new System.Drawing.Size(899, 660);
            this.gvClientes.TabIndex = 4;
            // 
            // Clientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1590, 750);
            this.Controls.Add(this.Divisoria);
            this.MaximizeBox = false;
            this.Name = "Clientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestão de Clientes";
            this.Load += new System.EventHandler(this.Clientes_Load);
            this.Divisoria.Panel1.ResumeLayout(false);
            this.Divisoria.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).EndInit();
            this.Divisoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvClientes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.SplitContainer Divisoria;
        public System.Windows.Forms.DataGridView gvClientes;
    }
}