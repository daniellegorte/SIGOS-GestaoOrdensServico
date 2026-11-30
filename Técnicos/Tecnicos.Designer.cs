namespace SIGOS.Forms
{
    partial class Tecnicos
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
            System.Windows.Forms.Button bExcluir;
            System.Windows.Forms.Button bVoltar;
            System.Windows.Forms.Button bCadastrar;
            this.lblTecnicoNome = new System.Windows.Forms.Label();
            this.lblTecnicoEspecialidade = new System.Windows.Forms.Label();
            this.lblTecnicoTelefone = new System.Windows.Forms.Label();
            this.tbNome = new System.Windows.Forms.TextBox();
            this.tbEspecialidade = new System.Windows.Forms.TextBox();
            this.tbTelefone = new System.Windows.Forms.TextBox();
            this.gvTecnicos = new System.Windows.Forms.DataGridView();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            bExcluir = new System.Windows.Forms.Button();
            bVoltar = new System.Windows.Forms.Button();
            bCadastrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvTecnicos)).BeginInit();
            this.SuspendLayout();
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
            bExcluir.Location = new System.Drawing.Point(241, 250);
            bExcluir.Margin = new System.Windows.Forms.Padding(2);
            bExcluir.Name = "bExcluir";
            bExcluir.Size = new System.Drawing.Size(155, 87);
            bExcluir.TabIndex = 36;
            bExcluir.Text = "Excluir";
            bExcluir.UseVisualStyleBackColor = false;
            // 
            // bVoltar
            // 
            bVoltar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bVoltar.FlatAppearance.BorderSize = 0;
            bVoltar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bVoltar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bVoltar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bVoltar.ForeColor = System.Drawing.Color.White;
            bVoltar.Location = new System.Drawing.Point(421, 250);
            bVoltar.Margin = new System.Windows.Forms.Padding(2);
            bVoltar.Name = "bVoltar";
            bVoltar.Size = new System.Drawing.Size(172, 87);
            bVoltar.TabIndex = 35;
            bVoltar.Text = "Voltar";
            bVoltar.UseVisualStyleBackColor = false;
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
            bCadastrar.Location = new System.Drawing.Point(617, 250);
            bCadastrar.Margin = new System.Windows.Forms.Padding(2);
            bCadastrar.Name = "bCadastrar";
            bCadastrar.Size = new System.Drawing.Size(150, 87);
            bCadastrar.TabIndex = 34;
            bCadastrar.Text = "Cadastrar";
            bCadastrar.UseVisualStyleBackColor = false;
            bCadastrar.Click += new System.EventHandler(this.bCadastrar_Click);
            // 
            // lblTecnicoNome
            // 
            this.lblTecnicoNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTecnicoNome.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblTecnicoNome.ForeColor = System.Drawing.Color.White;
            this.lblTecnicoNome.Location = new System.Drawing.Point(37, 70);
            this.lblTecnicoNome.Name = "lblTecnicoNome";
            this.lblTecnicoNome.Size = new System.Drawing.Size(181, 24);
            this.lblTecnicoNome.TabIndex = 27;
            this.lblTecnicoNome.Text = "NOME";
            this.lblTecnicoNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTecnicoEspecialidade
            // 
            this.lblTecnicoEspecialidade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTecnicoEspecialidade.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblTecnicoEspecialidade.ForeColor = System.Drawing.Color.White;
            this.lblTecnicoEspecialidade.Location = new System.Drawing.Point(37, 166);
            this.lblTecnicoEspecialidade.Name = "lblTecnicoEspecialidade";
            this.lblTecnicoEspecialidade.Size = new System.Drawing.Size(181, 27);
            this.lblTecnicoEspecialidade.TabIndex = 28;
            this.lblTecnicoEspecialidade.Text = "ESPECIALIDADE";
            this.lblTecnicoEspecialidade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTecnicoTelefone
            // 
            this.lblTecnicoTelefone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTecnicoTelefone.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblTecnicoTelefone.ForeColor = System.Drawing.Color.White;
            this.lblTecnicoTelefone.Location = new System.Drawing.Point(37, 269);
            this.lblTecnicoTelefone.Name = "lblTecnicoTelefone";
            this.lblTecnicoTelefone.Size = new System.Drawing.Size(181, 27);
            this.lblTecnicoTelefone.TabIndex = 29;
            this.lblTecnicoTelefone.Text = "TELEFONE";
            this.lblTecnicoTelefone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbNome
            // 
            this.tbNome.Location = new System.Drawing.Point(37, 97);
            this.tbNome.Name = "tbNome";
            this.tbNome.Size = new System.Drawing.Size(181, 20);
            this.tbNome.TabIndex = 30;
            // 
            // tbEspecialidade
            // 
            this.tbEspecialidade.Location = new System.Drawing.Point(37, 196);
            this.tbEspecialidade.Name = "tbEspecialidade";
            this.tbEspecialidade.Size = new System.Drawing.Size(181, 20);
            this.tbEspecialidade.TabIndex = 31;
            // 
            // tbTelefone
            // 
            this.tbTelefone.Location = new System.Drawing.Point(37, 299);
            this.tbTelefone.Name = "tbTelefone";
            this.tbTelefone.Size = new System.Drawing.Size(181, 20);
            this.tbTelefone.TabIndex = 32;
            // 
            // gvTecnicos
            // 
            this.gvTecnicos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gvTecnicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvTecnicos.Location = new System.Drawing.Point(241, 56);
            this.gvTecnicos.Name = "gvTecnicos";
            this.gvTecnicos.Size = new System.Drawing.Size(526, 176);
            this.gvTecnicos.TabIndex = 33;
            // 
            // lblSubtitulo2
            // 
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo2.Location = new System.Drawing.Point(1, -1);
            this.lblSubtitulo2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo2.Size = new System.Drawing.Size(657, 38);
            this.lblSubtitulo2.TabIndex = 37;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Tecnicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(800, 383);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(bExcluir);
            this.Controls.Add(bVoltar);
            this.Controls.Add(bCadastrar);
            this.Controls.Add(this.gvTecnicos);
            this.Controls.Add(this.tbTelefone);
            this.Controls.Add(this.tbEspecialidade);
            this.Controls.Add(this.tbNome);
            this.Controls.Add(this.lblTecnicoTelefone);
            this.Controls.Add(this.lblTecnicoEspecialidade);
            this.Controls.Add(this.lblTecnicoNome);
            this.Name = "Tecnicos";
            this.Text = "Tecnicos";
            this.Load += new System.EventHandler(this.Tecnicos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvTecnicos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTecnicoNome;
        private System.Windows.Forms.Label lblTecnicoEspecialidade;
        private System.Windows.Forms.Label lblTecnicoTelefone;
        public System.Windows.Forms.TextBox tbNome;
        public System.Windows.Forms.TextBox tbEspecialidade;
        public System.Windows.Forms.TextBox tbTelefone;
        public System.Windows.Forms.DataGridView gvTecnicos;
        private System.Windows.Forms.Label lblSubtitulo2;
    }
}