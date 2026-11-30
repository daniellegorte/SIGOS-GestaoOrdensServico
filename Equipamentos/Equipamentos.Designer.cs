namespace SIGOS.Forms
{
    partial class Equipamentos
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
            System.Windows.Forms.Button bPesquisar;
            System.Windows.Forms.Button bSair;
            System.Windows.Forms.Button bCadastrar;
            System.Windows.Forms.Button bExcluir;
            System.Windows.Forms.Button bEditar;
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbPesquisa = new System.Windows.Forms.TextBox();
            this.lblTitulo2ConsCadEquip = new System.Windows.Forms.Label();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblTitulo1GestDeEquip = new System.Windows.Forms.Label();
            this.gvEquipamentos = new System.Windows.Forms.DataGridView();
            bPesquisar = new System.Windows.Forms.Button();
            bSair = new System.Windows.Forms.Button();
            bCadastrar = new System.Windows.Forms.Button();
            bExcluir = new System.Windows.Forms.Button();
            bEditar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEquipamentos)).BeginInit();
            this.SuspendLayout();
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
            bPesquisar.Location = new System.Drawing.Point(5, 326);
            bPesquisar.Margin = new System.Windows.Forms.Padding(2);
            bPesquisar.Name = "bPesquisar";
            bPesquisar.Size = new System.Drawing.Size(343, 38);
            bPesquisar.TabIndex = 25;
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
            bSair.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bSair.ForeColor = System.Drawing.Color.White;
            bSair.Location = new System.Drawing.Point(121, 462);
            bSair.Margin = new System.Windows.Forms.Padding(2);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(112, 38);
            bSair.TabIndex = 24;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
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
            bCadastrar.Location = new System.Drawing.Point(5, 368);
            bCadastrar.Margin = new System.Windows.Forms.Padding(2);
            bCadastrar.Name = "bCadastrar";
            bCadastrar.Size = new System.Drawing.Size(112, 42);
            bCadastrar.TabIndex = 21;
            bCadastrar.Text = "Cadastrar";
            bCadastrar.UseVisualStyleBackColor = false;
            bCadastrar.Click += new System.EventHandler(this.bCadastrar_Click_1);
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
            bExcluir.Location = new System.Drawing.Point(237, 368);
            bExcluir.Margin = new System.Windows.Forms.Padding(2);
            bExcluir.Name = "bExcluir";
            bExcluir.Size = new System.Drawing.Size(112, 42);
            bExcluir.TabIndex = 23;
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
            bEditar.Location = new System.Drawing.Point(121, 368);
            bEditar.Margin = new System.Windows.Forms.Padding(2);
            bEditar.Name = "bEditar";
            bEditar.Size = new System.Drawing.Size(112, 42);
            bEditar.TabIndex = 22;
            bEditar.Text = "Editar";
            bEditar.UseVisualStyleBackColor = false;
            bEditar.Click += new System.EventHandler(this.bEditar_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.splitContainer1.Panel1.Controls.Add(this.tbPesquisa);
            this.splitContainer1.Panel1.Controls.Add(bPesquisar);
            this.splitContainer1.Panel1.Controls.Add(bSair);
            this.splitContainer1.Panel1.Controls.Add(bExcluir);
            this.splitContainer1.Panel1.Controls.Add(bEditar);
            this.splitContainer1.Panel1.Controls.Add(bCadastrar);
            this.splitContainer1.Panel1.Controls.Add(this.lblTitulo2ConsCadEquip);
            this.splitContainer1.Panel1.Controls.Add(this.lblSubtitulo2);
            this.splitContainer1.Panel1.Controls.Add(this.lblTitulo1GestDeEquip);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(230)))), ((int)(((byte)(227)))));
            this.splitContainer1.Panel2.Controls.Add(this.gvEquipamentos);
            this.splitContainer1.Size = new System.Drawing.Size(1055, 609);
            this.splitContainer1.SplitterDistance = 353;
            this.splitContainer1.TabIndex = 0;
            // 
            // tbPesquisa
            // 
            this.tbPesquisa.Location = new System.Drawing.Point(5, 301);
            this.tbPesquisa.Name = "tbPesquisa";
            this.tbPesquisa.Size = new System.Drawing.Size(343, 20);
            this.tbPesquisa.TabIndex = 26;
            // 
            // lblTitulo2ConsCadEquip
            // 
            this.lblTitulo2ConsCadEquip.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2ConsCadEquip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTitulo2ConsCadEquip.Location = new System.Drawing.Point(21, 139);
            this.lblTitulo2ConsCadEquip.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo2ConsCadEquip.Name = "lblTitulo2ConsCadEquip";
            this.lblTitulo2ConsCadEquip.Size = new System.Drawing.Size(288, 125);
            this.lblTitulo2ConsCadEquip.TabIndex = 20;
            this.lblTitulo2ConsCadEquip.Text = "Consulte e cadastre os equipamentos";
            this.lblTitulo2ConsCadEquip.Click += new System.EventHandler(this.lblTitulo2Clique_Click);
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(2, 571);
            this.lblSubtitulo2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(363, 38);
            this.lblSubtitulo2.TabIndex = 18;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo1GestDeEquip
            // 
            this.lblTitulo1GestDeEquip.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo1GestDeEquip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo1GestDeEquip.Location = new System.Drawing.Point(15, 50);
            this.lblTitulo1GestDeEquip.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo1GestDeEquip.Name = "lblTitulo1GestDeEquip";
            this.lblTitulo1GestDeEquip.Size = new System.Drawing.Size(294, 89);
            this.lblTitulo1GestDeEquip.TabIndex = 14;
            this.lblTitulo1GestDeEquip.Text = "Gestão de Equipamentos ";
            // 
            // gvEquipamentos
            // 
            this.gvEquipamentos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gvEquipamentos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gvEquipamentos.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.gvEquipamentos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.gvEquipamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEquipamentos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvEquipamentos.Location = new System.Drawing.Point(0, 0);
            this.gvEquipamentos.Name = "gvEquipamentos";
            this.gvEquipamentos.Size = new System.Drawing.Size(698, 609);
            this.gvEquipamentos.TabIndex = 0;
            // 
            // Equipamentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 609);
            this.Controls.Add(this.splitContainer1);
            this.Name = "Equipamentos";
            this.Text = "Equipamentos";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvEquipamentos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblTitulo1GestDeEquip;
        private System.Windows.Forms.Label lblTitulo2ConsCadEquip;
        public System.Windows.Forms.DataGridView gvEquipamentos;
        public System.Windows.Forms.TextBox tbPesquisa;
    }
}