namespace SIGOS.Forms
{
    partial class Funcionalidades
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
            System.Windows.Forms.Button bClientes;
            System.Windows.Forms.Button bEquipamentos;
            System.Windows.Forms.Button bTecnicos;
            System.Windows.Forms.Button bOrdemServico;
            System.Windows.Forms.Button bServicos;
            System.Windows.Forms.Button bRelatorios;
            System.Windows.Forms.Button bEncerrar;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Funcionalidades));
            this.Divisoria = new System.Windows.Forms.SplitContainer();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblFuncionalidades = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pbTelaInicial = new System.Windows.Forms.PictureBox();
            bClientes = new System.Windows.Forms.Button();
            bEquipamentos = new System.Windows.Forms.Button();
            bTecnicos = new System.Windows.Forms.Button();
            bOrdemServico = new System.Windows.Forms.Button();
            bServicos = new System.Windows.Forms.Button();
            bRelatorios = new System.Windows.Forms.Button();
            bEncerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).BeginInit();
            this.Divisoria.Panel1.SuspendLayout();
            this.Divisoria.Panel2.SuspendLayout();
            this.Divisoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTelaInicial)).BeginInit();
            this.SuspendLayout();
            // 
            // bClientes
            // 
            bClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bClientes.FlatAppearance.BorderSize = 0;
            bClientes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bClientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bClientes.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bClientes.ForeColor = System.Drawing.Color.WhiteSmoke;
            bClientes.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            bClientes.Location = new System.Drawing.Point(27, 398);
            bClientes.Name = "bClientes";
            bClientes.Size = new System.Drawing.Size(149, 107);
            bClientes.TabIndex = 0;
            bClientes.Text = "Clientes";
            bClientes.UseVisualStyleBackColor = false;
            bClientes.Click += new System.EventHandler(this.bClientes_Click);
            // 
            // bEquipamentos
            // 
            bEquipamentos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bEquipamentos.FlatAppearance.BorderSize = 0;
            bEquipamentos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEquipamentos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEquipamentos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bEquipamentos.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bEquipamentos.ForeColor = System.Drawing.Color.White;
            bEquipamentos.Location = new System.Drawing.Point(182, 398);
            bEquipamentos.Name = "bEquipamentos";
            bEquipamentos.Size = new System.Drawing.Size(149, 107);
            bEquipamentos.TabIndex = 1;
            bEquipamentos.Text = "Equipamentos";
            bEquipamentos.UseVisualStyleBackColor = false;
            bEquipamentos.Click += new System.EventHandler(this.bEquipamentos_Click);
            // 
            // bTecnicos
            // 
            bTecnicos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bTecnicos.FlatAppearance.BorderSize = 0;
            bTecnicos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bTecnicos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bTecnicos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bTecnicos.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bTecnicos.ForeColor = System.Drawing.Color.White;
            bTecnicos.Location = new System.Drawing.Point(337, 398);
            bTecnicos.Name = "bTecnicos";
            bTecnicos.Size = new System.Drawing.Size(149, 107);
            bTecnicos.TabIndex = 2;
            bTecnicos.Text = "Técnicos";
            bTecnicos.UseVisualStyleBackColor = false;
            bTecnicos.Click += new System.EventHandler(this.bTecnicos_Click);
            // 
            // bOrdemServico
            // 
            bOrdemServico.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bOrdemServico.FlatAppearance.BorderSize = 0;
            bOrdemServico.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bOrdemServico.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bOrdemServico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bOrdemServico.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bOrdemServico.ForeColor = System.Drawing.Color.White;
            bOrdemServico.Location = new System.Drawing.Point(27, 511);
            bOrdemServico.Name = "bOrdemServico";
            bOrdemServico.Size = new System.Drawing.Size(149, 107);
            bOrdemServico.TabIndex = 3;
            bOrdemServico.Text = "Ordens de Serviço";
            bOrdemServico.UseVisualStyleBackColor = false;
            bOrdemServico.Click += new System.EventHandler(this.bOrdemServico_Click);
            // 
            // bServicos
            // 
            bServicos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bServicos.FlatAppearance.BorderSize = 0;
            bServicos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bServicos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bServicos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bServicos.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bServicos.ForeColor = System.Drawing.Color.White;
            bServicos.Location = new System.Drawing.Point(182, 511);
            bServicos.Name = "bServicos";
            bServicos.Size = new System.Drawing.Size(149, 107);
            bServicos.TabIndex = 4;
            bServicos.Text = "Serviços";
            bServicos.UseVisualStyleBackColor = false;
            bServicos.Click += new System.EventHandler(this.bServicos_Click);
            // 
            // bRelatorios
            // 
            bRelatorios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bRelatorios.FlatAppearance.BorderSize = 0;
            bRelatorios.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bRelatorios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bRelatorios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bRelatorios.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bRelatorios.ForeColor = System.Drawing.Color.White;
            bRelatorios.Location = new System.Drawing.Point(337, 511);
            bRelatorios.Name = "bRelatorios";
            bRelatorios.Size = new System.Drawing.Size(149, 107);
            bRelatorios.TabIndex = 5;
            bRelatorios.Text = "Relatórios";
            bRelatorios.UseVisualStyleBackColor = false;
            bRelatorios.Click += new System.EventHandler(this.bRelatorios_Click);
            // 
            // bEncerrar
            // 
            bEncerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bEncerrar.FlatAppearance.BorderSize = 0;
            bEncerrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEncerrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bEncerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bEncerrar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bEncerrar.ForeColor = System.Drawing.Color.White;
            bEncerrar.Location = new System.Drawing.Point(182, 655);
            bEncerrar.Name = "bEncerrar";
            bEncerrar.Size = new System.Drawing.Size(149, 47);
            bEncerrar.TabIndex = 6;
            bEncerrar.Text = "Encerrar";
            bEncerrar.UseVisualStyleBackColor = false;
            bEncerrar.Click += new System.EventHandler(this.bEncerrar_Click);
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
            this.Divisoria.Panel1.Controls.Add(this.lblSubtitulo2);
            this.Divisoria.Panel1.Controls.Add(this.lblFuncionalidades);
            this.Divisoria.Panel1.Controls.Add(this.lblTitulo2);
            this.Divisoria.Panel1.Controls.Add(bEncerrar);
            this.Divisoria.Panel1.Controls.Add(bRelatorios);
            this.Divisoria.Panel1.Controls.Add(bServicos);
            this.Divisoria.Panel1.Controls.Add(bOrdemServico);
            this.Divisoria.Panel1.Controls.Add(bTecnicos);
            this.Divisoria.Panel1.Controls.Add(bEquipamentos);
            this.Divisoria.Panel1.Controls.Add(bClientes);
            // 
            // Divisoria.Panel2
            // 
            this.Divisoria.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(230)))), ((int)(((byte)(227)))));
            this.Divisoria.Panel2.Controls.Add(this.lblSubtitulo);
            this.Divisoria.Panel2.Controls.Add(this.lblTitulo);
            this.Divisoria.Panel2.Controls.Add(this.pbTelaInicial);
            this.Divisoria.Size = new System.Drawing.Size(1247, 743);
            this.Divisoria.SplitterDistance = 525;
            this.Divisoria.SplitterWidth = 1;
            this.Divisoria.TabIndex = 1;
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
            // lblFuncionalidades
            // 
            this.lblFuncionalidades.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFuncionalidades.ForeColor = System.Drawing.Color.White;
            this.lblFuncionalidades.Location = new System.Drawing.Point(22, 358);
            this.lblFuncionalidades.Name = "lblFuncionalidades";
            this.lblFuncionalidades.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblFuncionalidades.Size = new System.Drawing.Size(497, 37);
            this.lblFuncionalidades.TabIndex = 4;
            this.lblFuncionalidades.Text = "Funcionalidades";
            this.lblFuncionalidades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo2.Location = new System.Drawing.Point(19, 24);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(500, 142);
            this.lblTitulo2.TabIndex = 4;
            this.lblTitulo2.Text = "Tudo o que você precisa a um clique de distância";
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
            // Funcionalidades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1247, 743);
            this.Controls.Add(this.Divisoria);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Funcionalidades";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIGOS – Sistema Integrado de Gestão de Ordem de Serviço";
            this.Load += new System.EventHandler(this.Funcionalidades_Load);
            this.Divisoria.Panel1.ResumeLayout(false);
            this.Divisoria.Panel2.ResumeLayout(false);
            this.Divisoria.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Divisoria)).EndInit();
            this.Divisoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbTelaInicial)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer Divisoria;
        private System.Windows.Forms.PictureBox pbTelaInicial;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblFuncionalidades;
        private System.Windows.Forms.Label lblSubtitulo2;
    }
}

