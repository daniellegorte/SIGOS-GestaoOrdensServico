namespace SIGOS.Forms
{
    partial class CadastroEquipamentos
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
            this.lblTitulo1 = new System.Windows.Forms.Label();
            this.lblCadastroTipo = new System.Windows.Forms.Label();
            this.tbCadastroTipo = new System.Windows.Forms.TextBox();
            this.lblCadastroMarca = new System.Windows.Forms.Label();
            this.lblCadastroModelo = new System.Windows.Forms.Label();
            this.lblCadastroNumDeSerie = new System.Windows.Forms.Label();
            this.lblCadastroDefeitoInformado = new System.Windows.Forms.Label();
            this.tbCadastroMarca = new System.Windows.Forms.TextBox();
            this.tbCadastroModelo = new System.Windows.Forms.TextBox();
            this.tbCadastroNumDeSerie = new System.Windows.Forms.TextBox();
            this.tbCadastroDefeitoInformado = new System.Windows.Forms.TextBox();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblFormatacaoTipo = new System.Windows.Forms.Label();
            this.lblFormatacaoMarca = new System.Windows.Forms.Label();
            this.lblFormatacaoModelo = new System.Windows.Forms.Label();
            this.lblFormatacaoNumDeSerie = new System.Windows.Forms.Label();
            this.lblFormatacaoDefeitoInformado = new System.Windows.Forms.Label();
            this.lblCadastroCliente = new System.Windows.Forms.Label();
            this.cbCadastroCliente = new System.Windows.Forms.ComboBox();
            this.lblSubtitulo3 = new System.Windows.Forms.Label();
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
            bCadastrar.Location = new System.Drawing.Point(362, 599);
            bCadastrar.Name = "bCadastrar";
            bCadastrar.Size = new System.Drawing.Size(150, 35);
            bCadastrar.TabIndex = 42;
            bCadastrar.Text = "Cadastrar";
            bCadastrar.UseVisualStyleBackColor = false;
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
            bSair.Location = new System.Drawing.Point(69, 599);
            bSair.Name = "bSair";
            bSair.Size = new System.Drawing.Size(146, 35);
            bSair.TabIndex = 43;
            bSair.Text = "Sair";
            bSair.UseVisualStyleBackColor = false;
            bSair.Click += new System.EventHandler(this.bSair_Click);
            // 
            // lblTitulo1
            // 
            this.lblTitulo1.AutoSize = true;
            this.lblTitulo1.Font = new System.Drawing.Font("Lucida Bright", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo1.Location = new System.Drawing.Point(63, 35);
            this.lblTitulo1.Name = "lblTitulo1";
            this.lblTitulo1.Size = new System.Drawing.Size(449, 36);
            this.lblTitulo1.TabIndex = 0;
            this.lblTitulo1.Text = "Cadastro de Equipamentos";
            this.lblTitulo1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblCadastroTipo
            // 
            this.lblCadastroTipo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroTipo.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroTipo.ForeColor = System.Drawing.Color.White;
            this.lblCadastroTipo.Location = new System.Drawing.Point(23, 177);
            this.lblCadastroTipo.Name = "lblCadastroTipo";
            this.lblCadastroTipo.Size = new System.Drawing.Size(184, 35);
            this.lblCadastroTipo.TabIndex = 26;
            this.lblCadastroTipo.Text = "TIPO";
            this.lblCadastroTipo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbCadastroTipo
            // 
            this.tbCadastroTipo.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCadastroTipo.ForeColor = System.Drawing.Color.Silver;
            this.tbCadastroTipo.Location = new System.Drawing.Point(229, 177);
            this.tbCadastroTipo.Multiline = true;
            this.tbCadastroTipo.Name = "tbCadastroTipo";
            this.tbCadastroTipo.Size = new System.Drawing.Size(324, 35);
            this.tbCadastroTipo.TabIndex = 27;
            // 
            // lblCadastroMarca
            // 
            this.lblCadastroMarca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroMarca.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroMarca.ForeColor = System.Drawing.Color.White;
            this.lblCadastroMarca.Location = new System.Drawing.Point(23, 243);
            this.lblCadastroMarca.Name = "lblCadastroMarca";
            this.lblCadastroMarca.Size = new System.Drawing.Size(181, 35);
            this.lblCadastroMarca.TabIndex = 28;
            this.lblCadastroMarca.Text = "MARCA";
            this.lblCadastroMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCadastroModelo
            // 
            this.lblCadastroModelo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroModelo.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroModelo.ForeColor = System.Drawing.Color.White;
            this.lblCadastroModelo.Location = new System.Drawing.Point(23, 310);
            this.lblCadastroModelo.Name = "lblCadastroModelo";
            this.lblCadastroModelo.Size = new System.Drawing.Size(181, 35);
            this.lblCadastroModelo.TabIndex = 29;
            this.lblCadastroModelo.Text = "MODELO";
            this.lblCadastroModelo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCadastroNumDeSerie
            // 
            this.lblCadastroNumDeSerie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroNumDeSerie.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroNumDeSerie.ForeColor = System.Drawing.Color.White;
            this.lblCadastroNumDeSerie.Location = new System.Drawing.Point(23, 378);
            this.lblCadastroNumDeSerie.Name = "lblCadastroNumDeSerie";
            this.lblCadastroNumDeSerie.Size = new System.Drawing.Size(181, 35);
            this.lblCadastroNumDeSerie.TabIndex = 30;
            this.lblCadastroNumDeSerie.Text = "Número de Série";
            this.lblCadastroNumDeSerie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCadastroDefeitoInformado
            // 
            this.lblCadastroDefeitoInformado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroDefeitoInformado.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroDefeitoInformado.ForeColor = System.Drawing.Color.White;
            this.lblCadastroDefeitoInformado.Location = new System.Drawing.Point(23, 446);
            this.lblCadastroDefeitoInformado.Name = "lblCadastroDefeitoInformado";
            this.lblCadastroDefeitoInformado.Size = new System.Drawing.Size(181, 35);
            this.lblCadastroDefeitoInformado.TabIndex = 31;
            this.lblCadastroDefeitoInformado.Text = "Defeito Informado";
            this.lblCadastroDefeitoInformado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbCadastroMarca
            // 
            this.tbCadastroMarca.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCadastroMarca.ForeColor = System.Drawing.Color.Silver;
            this.tbCadastroMarca.Location = new System.Drawing.Point(229, 243);
            this.tbCadastroMarca.Multiline = true;
            this.tbCadastroMarca.Name = "tbCadastroMarca";
            this.tbCadastroMarca.Size = new System.Drawing.Size(324, 35);
            this.tbCadastroMarca.TabIndex = 32;
            // 
            // tbCadastroModelo
            // 
            this.tbCadastroModelo.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCadastroModelo.ForeColor = System.Drawing.Color.Silver;
            this.tbCadastroModelo.Location = new System.Drawing.Point(229, 310);
            this.tbCadastroModelo.Multiline = true;
            this.tbCadastroModelo.Name = "tbCadastroModelo";
            this.tbCadastroModelo.Size = new System.Drawing.Size(324, 35);
            this.tbCadastroModelo.TabIndex = 33;
            // 
            // tbCadastroNumDeSerie
            // 
            this.tbCadastroNumDeSerie.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCadastroNumDeSerie.ForeColor = System.Drawing.Color.Silver;
            this.tbCadastroNumDeSerie.Location = new System.Drawing.Point(229, 378);
            this.tbCadastroNumDeSerie.Multiline = true;
            this.tbCadastroNumDeSerie.Name = "tbCadastroNumDeSerie";
            this.tbCadastroNumDeSerie.Size = new System.Drawing.Size(324, 35);
            this.tbCadastroNumDeSerie.TabIndex = 34;
            // 
            // tbCadastroDefeitoInformado
            // 
            this.tbCadastroDefeitoInformado.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.tbCadastroDefeitoInformado.ForeColor = System.Drawing.Color.Silver;
            this.tbCadastroDefeitoInformado.Location = new System.Drawing.Point(229, 446);
            this.tbCadastroDefeitoInformado.Multiline = true;
            this.tbCadastroDefeitoInformado.Name = "tbCadastroDefeitoInformado";
            this.tbCadastroDefeitoInformado.Size = new System.Drawing.Size(324, 35);
            this.tbCadastroDefeitoInformado.TabIndex = 35;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.AutoSize = true;
            this.lblTitulo2.Font = new System.Drawing.Font("Lucida Bright", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTitulo2.Location = new System.Drawing.Point(25, 94);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(525, 23);
            this.lblTitulo2.TabIndex = 36;
            this.lblTitulo2.Text = "Cadastre aqui as especificações dos equipamentos";
            this.lblTitulo2.Click += new System.EventHandler(this.lblTitulo2_Click);
            // 
            // lblFormatacaoTipo
            // 
            this.lblFormatacaoTipo.AutoSize = true;
            this.lblFormatacaoTipo.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFormatacaoTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoTipo.Location = new System.Drawing.Point(226, 158);
            this.lblFormatacaoTipo.Name = "lblFormatacaoTipo";
            this.lblFormatacaoTipo.Size = new System.Drawing.Size(222, 16);
            this.lblFormatacaoTipo.TabIndex = 37;
            this.lblFormatacaoTipo.Text = "Digite o Tipo de Equipamento";
            // 
            // lblFormatacaoMarca
            // 
            this.lblFormatacaoMarca.AutoSize = true;
            this.lblFormatacaoMarca.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFormatacaoMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoMarca.Location = new System.Drawing.Point(226, 224);
            this.lblFormatacaoMarca.Name = "lblFormatacaoMarca";
            this.lblFormatacaoMarca.Size = new System.Drawing.Size(229, 16);
            this.lblFormatacaoMarca.TabIndex = 38;
            this.lblFormatacaoMarca.Text = "Digite a Marca do Equipamento";
            // 
            // lblFormatacaoModelo
            // 
            this.lblFormatacaoModelo.AutoSize = true;
            this.lblFormatacaoModelo.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFormatacaoModelo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoModelo.Location = new System.Drawing.Point(226, 291);
            this.lblFormatacaoModelo.Name = "lblFormatacaoModelo";
            this.lblFormatacaoModelo.Size = new System.Drawing.Size(243, 16);
            this.lblFormatacaoModelo.TabIndex = 39;
            this.lblFormatacaoModelo.Text = "Digite o Modelo do Equipamento";
            this.lblFormatacaoModelo.Click += new System.EventHandler(this.lblFormatacaoModelo_Click);
            // 
            // lblFormatacaoNumDeSerie
            // 
            this.lblFormatacaoNumDeSerie.AutoSize = true;
            this.lblFormatacaoNumDeSerie.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFormatacaoNumDeSerie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoNumDeSerie.Location = new System.Drawing.Point(226, 359);
            this.lblFormatacaoNumDeSerie.Name = "lblFormatacaoNumDeSerie";
            this.lblFormatacaoNumDeSerie.Size = new System.Drawing.Size(310, 16);
            this.lblFormatacaoNumDeSerie.TabIndex = 40;
            this.lblFormatacaoNumDeSerie.Text = "Digite o Número de Série do Equipamento";
            // 
            // lblFormatacaoDefeitoInformado
            // 
            this.lblFormatacaoDefeitoInformado.AutoSize = true;
            this.lblFormatacaoDefeitoInformado.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFormatacaoDefeitoInformado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblFormatacaoDefeitoInformado.Location = new System.Drawing.Point(226, 427);
            this.lblFormatacaoDefeitoInformado.Name = "lblFormatacaoDefeitoInformado";
            this.lblFormatacaoDefeitoInformado.Size = new System.Drawing.Size(324, 16);
            this.lblFormatacaoDefeitoInformado.TabIndex = 41;
            this.lblFormatacaoDefeitoInformado.Text = "Digite o Defeito Informado do Equipamento";
            this.lblFormatacaoDefeitoInformado.Click += new System.EventHandler(this.lblFormatacaoDefeitoInformado_Click);
            // 
            // lblCadastroCliente
            // 
            this.lblCadastroCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblCadastroCliente.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblCadastroCliente.ForeColor = System.Drawing.Color.White;
            this.lblCadastroCliente.Location = new System.Drawing.Point(20, 515);
            this.lblCadastroCliente.Name = "lblCadastroCliente";
            this.lblCadastroCliente.Size = new System.Drawing.Size(184, 37);
            this.lblCadastroCliente.TabIndex = 44;
            this.lblCadastroCliente.Text = "CLIENTE";
            this.lblCadastroCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbCadastroCliente
            // 
            this.cbCadastroCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCadastroCliente.FormattingEnabled = true;
            this.cbCadastroCliente.Location = new System.Drawing.Point(229, 524);
            this.cbCadastroCliente.Name = "cbCadastroCliente";
            this.cbCadastroCliente.Size = new System.Drawing.Size(324, 21);
            this.cbCadastroCliente.TabIndex = 45;
            // 
            // lblSubtitulo3
            // 
            this.lblSubtitulo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo3.Location = new System.Drawing.Point(26, 678);
            this.lblSubtitulo3.Name = "lblSubtitulo3";
            this.lblSubtitulo3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSubtitulo3.Size = new System.Drawing.Size(527, 16);
            this.lblSubtitulo3.TabIndex = 46;
            this.lblSubtitulo3.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CadastroEquipamentos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(581, 703);
            this.Controls.Add(this.lblSubtitulo3);
            this.Controls.Add(this.cbCadastroCliente);
            this.Controls.Add(this.lblCadastroCliente);
            this.Controls.Add(bSair);
            this.Controls.Add(bCadastrar);
            this.Controls.Add(this.lblFormatacaoDefeitoInformado);
            this.Controls.Add(this.lblFormatacaoNumDeSerie);
            this.Controls.Add(this.lblFormatacaoModelo);
            this.Controls.Add(this.lblFormatacaoMarca);
            this.Controls.Add(this.lblFormatacaoTipo);
            this.Controls.Add(this.lblTitulo2);
            this.Controls.Add(this.tbCadastroDefeitoInformado);
            this.Controls.Add(this.tbCadastroNumDeSerie);
            this.Controls.Add(this.tbCadastroModelo);
            this.Controls.Add(this.tbCadastroMarca);
            this.Controls.Add(this.lblCadastroDefeitoInformado);
            this.Controls.Add(this.lblCadastroNumDeSerie);
            this.Controls.Add(this.lblCadastroModelo);
            this.Controls.Add(this.lblCadastroMarca);
            this.Controls.Add(this.tbCadastroTipo);
            this.Controls.Add(this.lblCadastroTipo);
            this.Controls.Add(this.lblTitulo1);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.MaximizeBox = false;
            this.Name = "CadastroEquipamentos";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CadastroEquipamentos";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.CadastroEquipamentos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo1;
        private System.Windows.Forms.Label lblCadastroTipo;
        public System.Windows.Forms.TextBox tbCadastroTipo;
        private System.Windows.Forms.Label lblCadastroMarca;
        private System.Windows.Forms.Label lblCadastroModelo;
        private System.Windows.Forms.Label lblCadastroNumDeSerie;
        private System.Windows.Forms.Label lblCadastroDefeitoInformado;
        public System.Windows.Forms.TextBox tbCadastroMarca;
        public System.Windows.Forms.TextBox tbCadastroModelo;
        public System.Windows.Forms.TextBox tbCadastroNumDeSerie;
        public System.Windows.Forms.TextBox tbCadastroDefeitoInformado;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblFormatacaoTipo;
        private System.Windows.Forms.Label lblFormatacaoMarca;
        private System.Windows.Forms.Label lblFormatacaoModelo;
        private System.Windows.Forms.Label lblFormatacaoNumDeSerie;
        private System.Windows.Forms.Label lblFormatacaoDefeitoInformado;
        private System.Windows.Forms.Label lblCadastroCliente;
        private System.Windows.Forms.Label lblSubtitulo3;
        public System.Windows.Forms.ComboBox cbCadastroCliente;
    }
}