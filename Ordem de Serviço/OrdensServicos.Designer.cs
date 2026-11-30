namespace SIGOS.Forms
{
    partial class OrdensServicos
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
            System.Windows.Forms.Button bVoltar;
            System.Windows.Forms.Button bLimpar;
            System.Windows.Forms.Button bSalvar;
            System.Windows.Forms.Button bExecutarOS;
            this.lblTitulo1 = new System.Windows.Forms.Label();
            this.lblOrdensServicosNumero = new System.Windows.Forms.Label();
            this.lblOrdensServicosCliente = new System.Windows.Forms.Label();
            this.lblOrdensServicosEquipamentos = new System.Windows.Forms.Label();
            this.lblOrdensServicosDatadeAbertura = new System.Windows.Forms.Label();
            this.lblOrdensServicosDescricaodeProblemas = new System.Windows.Forms.Label();
            this.lblOrdensServicosPrioridade = new System.Windows.Forms.Label();
            this.lblOrdensServicosStatus = new System.Windows.Forms.Label();
            this.tbOSNumero = new System.Windows.Forms.TextBox();
            this.tbOSCliente = new System.Windows.Forms.ComboBox();
            this.cbOSEquipamentos = new System.Windows.Forms.ComboBox();
            this.dtpOSDatadeAbertura = new System.Windows.Forms.DateTimePicker();
            this.tbOSDescricaodeProblemas = new System.Windows.Forms.TextBox();
            this.cbOSPrioridade = new System.Windows.Forms.ComboBox();
            this.cbOSStatus = new System.Windows.Forms.ComboBox();
            this.lblSubtitulo3 = new System.Windows.Forms.Label();
            bVoltar = new System.Windows.Forms.Button();
            bLimpar = new System.Windows.Forms.Button();
            bSalvar = new System.Windows.Forms.Button();
            bExecutarOS = new System.Windows.Forms.Button();
            this.SuspendLayout();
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
            bVoltar.Location = new System.Drawing.Point(41, 410);
            bVoltar.Margin = new System.Windows.Forms.Padding(2);
            bVoltar.Name = "bVoltar";
            bVoltar.Size = new System.Drawing.Size(112, 38);
            bVoltar.TabIndex = 52;
            bVoltar.Text = "Voltar";
            bVoltar.UseVisualStyleBackColor = false;
            bVoltar.Click += new System.EventHandler(this.bVoltar_Click);
            // 
            // bLimpar
            // 
            bLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bLimpar.FlatAppearance.BorderSize = 0;
            bLimpar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bLimpar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bLimpar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bLimpar.ForeColor = System.Drawing.Color.White;
            bLimpar.Location = new System.Drawing.Point(189, 410);
            bLimpar.Margin = new System.Windows.Forms.Padding(2);
            bLimpar.Name = "bLimpar";
            bLimpar.Size = new System.Drawing.Size(112, 38);
            bLimpar.TabIndex = 53;
            bLimpar.Text = "Limpar";
            bLimpar.UseVisualStyleBackColor = false;
            bLimpar.Click += new System.EventHandler(this.bLimpar_Click);
            // 
            // bSalvar
            // 
            bSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bSalvar.FlatAppearance.BorderSize = 0;
            bSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bSalvar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bSalvar.ForeColor = System.Drawing.Color.White;
            bSalvar.Location = new System.Drawing.Point(338, 410);
            bSalvar.Margin = new System.Windows.Forms.Padding(2);
            bSalvar.Name = "bSalvar";
            bSalvar.Size = new System.Drawing.Size(112, 38);
            bSalvar.TabIndex = 54;
            bSalvar.Text = "Salvar";
            bSalvar.UseVisualStyleBackColor = false;
            bSalvar.Click += new System.EventHandler(this.bSalvar_Click);
            // 
            // lblTitulo1
            // 
            this.lblTitulo1.AutoSize = true;
            this.lblTitulo1.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo1.Location = new System.Drawing.Point(140, 19);
            this.lblTitulo1.Name = "lblTitulo1";
            this.lblTitulo1.Size = new System.Drawing.Size(330, 36);
            this.lblTitulo1.TabIndex = 0;
            this.lblTitulo1.Text = "Ordens de Serviços";
            // 
            // lblOrdensServicosNumero
            // 
            this.lblOrdensServicosNumero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosNumero.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosNumero.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosNumero.Location = new System.Drawing.Point(98, 78);
            this.lblOrdensServicosNumero.Name = "lblOrdensServicosNumero";
            this.lblOrdensServicosNumero.Size = new System.Drawing.Size(184, 20);
            this.lblOrdensServicosNumero.TabIndex = 27;
            this.lblOrdensServicosNumero.Text = "NÚMERO";
            this.lblOrdensServicosNumero.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosCliente
            // 
            this.lblOrdensServicosCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosCliente.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosCliente.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosCliente.Location = new System.Drawing.Point(98, 119);
            this.lblOrdensServicosCliente.Name = "lblOrdensServicosCliente";
            this.lblOrdensServicosCliente.Size = new System.Drawing.Size(184, 21);
            this.lblOrdensServicosCliente.TabIndex = 28;
            this.lblOrdensServicosCliente.Text = "CLIENTE";
            this.lblOrdensServicosCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosEquipamentos
            // 
            this.lblOrdensServicosEquipamentos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosEquipamentos.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosEquipamentos.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosEquipamentos.Location = new System.Drawing.Point(98, 163);
            this.lblOrdensServicosEquipamentos.Name = "lblOrdensServicosEquipamentos";
            this.lblOrdensServicosEquipamentos.Size = new System.Drawing.Size(184, 21);
            this.lblOrdensServicosEquipamentos.TabIndex = 29;
            this.lblOrdensServicosEquipamentos.Text = "EQUIPAMENTOS";
            this.lblOrdensServicosEquipamentos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosDatadeAbertura
            // 
            this.lblOrdensServicosDatadeAbertura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosDatadeAbertura.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosDatadeAbertura.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosDatadeAbertura.Location = new System.Drawing.Point(98, 205);
            this.lblOrdensServicosDatadeAbertura.Name = "lblOrdensServicosDatadeAbertura";
            this.lblOrdensServicosDatadeAbertura.Size = new System.Drawing.Size(184, 20);
            this.lblOrdensServicosDatadeAbertura.TabIndex = 30;
            this.lblOrdensServicosDatadeAbertura.Text = "DATA DE ABERTURA";
            this.lblOrdensServicosDatadeAbertura.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosDescricaodeProblemas
            // 
            this.lblOrdensServicosDescricaodeProblemas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosDescricaodeProblemas.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosDescricaodeProblemas.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosDescricaodeProblemas.Location = new System.Drawing.Point(98, 337);
            this.lblOrdensServicosDescricaodeProblemas.Name = "lblOrdensServicosDescricaodeProblemas";
            this.lblOrdensServicosDescricaodeProblemas.Size = new System.Drawing.Size(184, 35);
            this.lblOrdensServicosDescricaodeProblemas.TabIndex = 31;
            this.lblOrdensServicosDescricaodeProblemas.Text = "DESCRIÇÃO DE PROBLEMAS";
            this.lblOrdensServicosDescricaodeProblemas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosPrioridade
            // 
            this.lblOrdensServicosPrioridade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosPrioridade.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosPrioridade.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosPrioridade.Location = new System.Drawing.Point(98, 248);
            this.lblOrdensServicosPrioridade.Name = "lblOrdensServicosPrioridade";
            this.lblOrdensServicosPrioridade.Size = new System.Drawing.Size(184, 21);
            this.lblOrdensServicosPrioridade.TabIndex = 32;
            this.lblOrdensServicosPrioridade.Text = "PRIORIDADE";
            this.lblOrdensServicosPrioridade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrdensServicosStatus
            // 
            this.lblOrdensServicosStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblOrdensServicosStatus.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblOrdensServicosStatus.ForeColor = System.Drawing.Color.White;
            this.lblOrdensServicosStatus.Location = new System.Drawing.Point(98, 292);
            this.lblOrdensServicosStatus.Name = "lblOrdensServicosStatus";
            this.lblOrdensServicosStatus.Size = new System.Drawing.Size(184, 21);
            this.lblOrdensServicosStatus.TabIndex = 33;
            this.lblOrdensServicosStatus.Text = "STATUS";
            this.lblOrdensServicosStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbOSNumero
            // 
            this.tbOSNumero.Location = new System.Drawing.Point(314, 78);
            this.tbOSNumero.Name = "tbOSNumero";
            this.tbOSNumero.ReadOnly = true;
            this.tbOSNumero.Size = new System.Drawing.Size(200, 20);
            this.tbOSNumero.TabIndex = 34;
            this.tbOSNumero.TabStop = false;
            this.tbOSNumero.TextChanged += new System.EventHandler(this.tbOSNumero_TextChanged);
            // 
            // tbOSCliente
            // 
            this.tbOSCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tbOSCliente.FormattingEnabled = true;
            this.tbOSCliente.Location = new System.Drawing.Point(314, 120);
            this.tbOSCliente.Name = "tbOSCliente";
            this.tbOSCliente.Size = new System.Drawing.Size(200, 21);
            this.tbOSCliente.TabIndex = 46;
            this.tbOSCliente.SelectedIndexChanged += new System.EventHandler(this.tbOSCliente_SelectedIndexChanged);
            // 
            // cbOSEquipamentos
            // 
            this.cbOSEquipamentos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOSEquipamentos.FormattingEnabled = true;
            this.cbOSEquipamentos.Location = new System.Drawing.Point(314, 163);
            this.cbOSEquipamentos.Name = "cbOSEquipamentos";
            this.cbOSEquipamentos.Size = new System.Drawing.Size(200, 21);
            this.cbOSEquipamentos.TabIndex = 47;
            // 
            // dtpOSDatadeAbertura
            // 
            this.dtpOSDatadeAbertura.Location = new System.Drawing.Point(314, 205);
            this.dtpOSDatadeAbertura.Name = "dtpOSDatadeAbertura";
            this.dtpOSDatadeAbertura.Size = new System.Drawing.Size(200, 20);
            this.dtpOSDatadeAbertura.TabIndex = 48;
            // 
            // tbOSDescricaodeProblemas
            // 
            this.tbOSDescricaodeProblemas.Location = new System.Drawing.Point(314, 337);
            this.tbOSDescricaodeProblemas.Multiline = true;
            this.tbOSDescricaodeProblemas.Name = "tbOSDescricaodeProblemas";
            this.tbOSDescricaodeProblemas.Size = new System.Drawing.Size(200, 34);
            this.tbOSDescricaodeProblemas.TabIndex = 49;
            // 
            // cbOSPrioridade
            // 
            this.cbOSPrioridade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOSPrioridade.FormattingEnabled = true;
            this.cbOSPrioridade.Items.AddRange(new object[] {
            "BAIXA",
            "MÉDIA",
            "ALTA"});
            this.cbOSPrioridade.Location = new System.Drawing.Point(314, 248);
            this.cbOSPrioridade.Name = "cbOSPrioridade";
            this.cbOSPrioridade.Size = new System.Drawing.Size(200, 21);
            this.cbOSPrioridade.TabIndex = 50;
            // 
            // cbOSStatus
            // 
            this.cbOSStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOSStatus.FormattingEnabled = true;
            this.cbOSStatus.Items.AddRange(new object[] {
            "Aberta",
            "Em diagnóstico",
            "Aguardando aprovação",
            "Em execução",
            "Concluída"});
            this.cbOSStatus.Location = new System.Drawing.Point(314, 292);
            this.cbOSStatus.Name = "cbOSStatus";
            this.cbOSStatus.Size = new System.Drawing.Size(200, 21);
            this.cbOSStatus.TabIndex = 51;
            // 
            // lblSubtitulo3
            // 
            this.lblSubtitulo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo3.Location = new System.Drawing.Point(59, 467);
            this.lblSubtitulo3.Name = "lblSubtitulo3";
            this.lblSubtitulo3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo3.Size = new System.Drawing.Size(527, 16);
            this.lblSubtitulo3.TabIndex = 55;
            this.lblSubtitulo3.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bExecutarOS
            // 
            bExecutarOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            bExecutarOS.FlatAppearance.BorderSize = 0;
            bExecutarOS.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bExecutarOS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(120)))), ((int)(((byte)(79)))));
            bExecutarOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            bExecutarOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            bExecutarOS.ForeColor = System.Drawing.Color.White;
            bExecutarOS.Location = new System.Drawing.Point(484, 410);
            bExecutarOS.Margin = new System.Windows.Forms.Padding(2);
            bExecutarOS.Name = "bExecutarOS";
            bExecutarOS.Size = new System.Drawing.Size(112, 38);
            bExecutarOS.TabIndex = 56;
            bExecutarOS.Text = "- Executar OS";
            bExecutarOS.UseVisualStyleBackColor = false;
            bExecutarOS.Click += new System.EventHandler(this.bExecutarOS_Click);
            // 
            // OrdensServicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(631, 492);
            this.Controls.Add(bExecutarOS);
            this.Controls.Add(this.lblSubtitulo3);
            this.Controls.Add(bSalvar);
            this.Controls.Add(bLimpar);
            this.Controls.Add(bVoltar);
            this.Controls.Add(this.cbOSStatus);
            this.Controls.Add(this.cbOSPrioridade);
            this.Controls.Add(this.tbOSDescricaodeProblemas);
            this.Controls.Add(this.dtpOSDatadeAbertura);
            this.Controls.Add(this.cbOSEquipamentos);
            this.Controls.Add(this.tbOSCliente);
            this.Controls.Add(this.tbOSNumero);
            this.Controls.Add(this.lblOrdensServicosStatus);
            this.Controls.Add(this.lblOrdensServicosPrioridade);
            this.Controls.Add(this.lblOrdensServicosDescricaodeProblemas);
            this.Controls.Add(this.lblOrdensServicosDatadeAbertura);
            this.Controls.Add(this.lblOrdensServicosEquipamentos);
            this.Controls.Add(this.lblOrdensServicosCliente);
            this.Controls.Add(this.lblOrdensServicosNumero);
            this.Controls.Add(this.lblTitulo1);
            this.Name = "OrdensServicos";
            this.Text = "OrdensServicos";
            this.Load += new System.EventHandler(this.OrdensServicos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo1;
        private System.Windows.Forms.Label lblOrdensServicosNumero;
        private System.Windows.Forms.Label lblOrdensServicosCliente;
        private System.Windows.Forms.Label lblOrdensServicosEquipamentos;
        private System.Windows.Forms.Label lblOrdensServicosDatadeAbertura;
        private System.Windows.Forms.Label lblOrdensServicosDescricaodeProblemas;
        private System.Windows.Forms.Label lblOrdensServicosPrioridade;
        private System.Windows.Forms.Label lblOrdensServicosStatus;
        private System.Windows.Forms.Label lblSubtitulo3;
        public System.Windows.Forms.ComboBox tbOSCliente;
        public System.Windows.Forms.ComboBox cbOSEquipamentos;
        public System.Windows.Forms.TextBox tbOSNumero;
        public System.Windows.Forms.DateTimePicker dtpOSDatadeAbertura;
        public System.Windows.Forms.TextBox tbOSDescricaodeProblemas;
        public System.Windows.Forms.ComboBox cbOSPrioridade;
        public System.Windows.Forms.ComboBox cbOSStatus;
    }
}