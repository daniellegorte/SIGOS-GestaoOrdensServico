namespace SIGOS.Forms
{
    partial class ServicosOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.gbOS = new System.Windows.Forms.GroupBox();
            this.lblStatusTexto = new System.Windows.Forms.Label();
            this.lblStatusOS = new System.Windows.Forms.Label();
            this.btnCarregarOS = new System.Windows.Forms.Button();
            this.txtIdOS = new System.Windows.Forms.TextBox();
            this.lblNumeroOS = new System.Windows.Forms.Label();
            this.gbItemServico = new System.Windows.Forms.GroupBox();
            this.txtIdItem = new System.Windows.Forms.TextBox();
            this.txtTotalItem = new System.Windows.Forms.TextBox();
            this.lblTotalItem = new System.Windows.Forms.Label();
            this.txtDesconto = new System.Windows.Forms.TextBox();
            this.lblDesconto = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtPrecoUnitario = new System.Windows.Forms.TextBox();
            this.lblPrecoUnitario = new System.Windows.Forms.Label();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.lblQuantidade = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.dgvServicos = new System.Windows.Forms.DataGridView();
            this.lblTotalOSTexto = new System.Windows.Forms.Label();
            this.lblTotalOS = new System.Windows.Forms.Label();
            this.gbOS.SuspendLayout();
            this.gbItemServico.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(375, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Serviços e Custos da OS";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(421, 18);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Lançamento de itens de serviço, quantidades e valores";
            // 
            // gbOS
            // 
            this.gbOS.BackColor = System.Drawing.Color.White;
            this.gbOS.Controls.Add(this.lblStatusTexto);
            this.gbOS.Controls.Add(this.lblStatusOS);
            this.gbOS.Controls.Add(this.btnCarregarOS);
            this.gbOS.Controls.Add(this.txtIdOS);
            this.gbOS.Controls.Add(this.lblNumeroOS);
            this.gbOS.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            this.gbOS.Location = new System.Drawing.Point(23, 75);
            this.gbOS.Name = "gbOS";
            this.gbOS.Size = new System.Drawing.Size(810, 70);
            this.gbOS.TabIndex = 2;
            this.gbOS.TabStop = false;
            this.gbOS.Text = "Ordem de Serviço";
            // 
            // lblStatusTexto
            // 
            this.lblStatusTexto.AutoSize = true;
            this.lblStatusTexto.ForeColor = System.Drawing.Color.Black;
            this.lblStatusTexto.Location = new System.Drawing.Point(430, 31);
            this.lblStatusTexto.Name = "lblStatusTexto";
            this.lblStatusTexto.Size = new System.Drawing.Size(89, 18);
            this.lblStatusTexto.TabIndex = 4;
            this.lblStatusTexto.Text = "Status OS:";
            // 
            // lblStatusOS
            // 
            this.lblStatusOS.AutoSize = true;
            this.lblStatusOS.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblStatusOS.Location = new System.Drawing.Point(525, 31);
            this.lblStatusOS.Name = "lblStatusOS";
            this.lblStatusOS.Size = new System.Drawing.Size(137, 19);
            this.lblStatusOS.TabIndex = 3;
            this.lblStatusOS.Text = "Não carregada";
            // 
            // btnCarregarOS
            // 
            this.btnCarregarOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnCarregarOS.FlatAppearance.BorderSize = 0;
            this.btnCarregarOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarregarOS.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnCarregarOS.ForeColor = System.Drawing.Color.White;
            this.btnCarregarOS.Location = new System.Drawing.Point(235, 25);
            this.btnCarregarOS.Name = "btnCarregarOS";
            this.btnCarregarOS.Size = new System.Drawing.Size(120, 32);
            this.btnCarregarOS.TabIndex = 2;
            this.btnCarregarOS.Text = "Carregar OS";
            this.btnCarregarOS.UseVisualStyleBackColor = false;
            this.btnCarregarOS.Click += new System.EventHandler(this.btnCarregarOS_Click);
            // 
            // txtIdOS
            // 
            this.txtIdOS.Location = new System.Drawing.Point(120, 28);
            this.txtIdOS.Name = "txtIdOS";
            this.txtIdOS.Size = new System.Drawing.Size(100, 26);
            this.txtIdOS.TabIndex = 1;
            this.txtIdOS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIdOS_KeyPress);
            // 
            // lblNumeroOS
            // 
            this.lblNumeroOS.AutoSize = true;
            this.lblNumeroOS.Location = new System.Drawing.Point(15, 31);
            this.lblNumeroOS.Name = "lblNumeroOS";
            this.lblNumeroOS.Size = new System.Drawing.Size(105, 18);
            this.lblNumeroOS.TabIndex = 0;
            this.lblNumeroOS.Text = "Numero OS:";
            // 
            // gbItemServico
            // 
            this.gbItemServico.BackColor = System.Drawing.Color.White;
            this.gbItemServico.Controls.Add(this.txtIdItem);
            this.gbItemServico.Controls.Add(this.txtTotalItem);
            this.gbItemServico.Controls.Add(this.lblTotalItem);
            this.gbItemServico.Controls.Add(this.txtDesconto);
            this.gbItemServico.Controls.Add(this.lblDesconto);
            this.gbItemServico.Controls.Add(this.txtSubtotal);
            this.gbItemServico.Controls.Add(this.lblSubtotal);
            this.gbItemServico.Controls.Add(this.txtPrecoUnitario);
            this.gbItemServico.Controls.Add(this.lblPrecoUnitario);
            this.gbItemServico.Controls.Add(this.txtQuantidade);
            this.gbItemServico.Controls.Add(this.lblQuantidade);
            this.gbItemServico.Controls.Add(this.txtDescricao);
            this.gbItemServico.Controls.Add(this.lblDescricao);
            this.gbItemServico.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            this.gbItemServico.Location = new System.Drawing.Point(23, 155);
            this.gbItemServico.Name = "gbItemServico";
            this.gbItemServico.Size = new System.Drawing.Size(810, 135);
            this.gbItemServico.TabIndex = 3;
            this.gbItemServico.TabStop = false;
            this.gbItemServico.Text = "Dados do Serviço";
            // 
            // txtIdItem
            // 
            this.txtIdItem.Location = new System.Drawing.Point(745, 23);
            this.txtIdItem.Name = "txtIdItem";
            this.txtIdItem.Size = new System.Drawing.Size(45, 26);
            this.txtIdItem.TabIndex = 12;
            this.txtIdItem.Visible = false;
            // 
            // txtTotalItem
            // 
            this.txtTotalItem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTotalItem.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtTotalItem.ForeColor = System.Drawing.Color.DarkGreen;
            this.txtTotalItem.Location = new System.Drawing.Point(660, 85);
            this.txtTotalItem.Name = "txtTotalItem";
            this.txtTotalItem.ReadOnly = true;
            this.txtTotalItem.Size = new System.Drawing.Size(130, 26);
            this.txtTotalItem.TabIndex = 11;
            this.txtTotalItem.Text = "0,00";
            this.txtTotalItem.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotalItem
            // 
            this.lblTotalItem.AutoSize = true;
            this.lblTotalItem.Location = new System.Drawing.Point(656, 63);
            this.lblTotalItem.Name = "lblTotalItem";
            this.lblTotalItem.Size = new System.Drawing.Size(94, 18);
            this.lblTotalItem.TabIndex = 10;
            this.lblTotalItem.Text = "Total Item:";
            // 
            // txtDesconto
            // 
            this.txtDesconto.Location = new System.Drawing.Point(500, 85);
            this.txtDesconto.Name = "txtDesconto";
            this.txtDesconto.Size = new System.Drawing.Size(125, 26);
            this.txtDesconto.TabIndex = 9;
            this.txtDesconto.Text = "0,00";
            this.txtDesconto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDesconto.TextChanged += new System.EventHandler(this.txtCalculo_TextChanged);
            // 
            // lblDesconto
            // 
            this.lblDesconto.AutoSize = true;
            this.lblDesconto.Location = new System.Drawing.Point(496, 63);
            this.lblDesconto.Name = "lblDesconto";
            this.lblDesconto.Size = new System.Drawing.Size(127, 18);
            this.lblDesconto.TabIndex = 8;
            this.lblDesconto.Text = "Desconto (R$):";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSubtotal.Location = new System.Drawing.Point(340, 85);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(125, 26);
            this.txtSubtotal.TabIndex = 7;
            this.txtSubtotal.Text = "0,00";
            this.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(336, 63);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(115, 18);
            this.lblSubtotal.TabIndex = 6;
            this.lblSubtotal.Text = "Subtotal (R$):";
            // 
            // txtPrecoUnitario
            // 
            this.txtPrecoUnitario.Location = new System.Drawing.Point(180, 85);
            this.txtPrecoUnitario.Name = "txtPrecoUnitario";
            this.txtPrecoUnitario.Size = new System.Drawing.Size(125, 26);
            this.txtPrecoUnitario.TabIndex = 5;
            this.txtPrecoUnitario.Text = "0,00";
            this.txtPrecoUnitario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPrecoUnitario.TextChanged += new System.EventHandler(this.txtCalculo_TextChanged);
            // 
            // lblPrecoUnitario
            // 
            this.lblPrecoUnitario.AutoSize = true;
            this.lblPrecoUnitario.Location = new System.Drawing.Point(176, 63);
            this.lblPrecoUnitario.Name = "lblPrecoUnitario";
            this.lblPrecoUnitario.Size = new System.Drawing.Size(136, 18);
            this.lblPrecoUnitario.TabIndex = 4;
            this.lblPrecoUnitario.Text = "Preço Unit. (R$):";
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Location = new System.Drawing.Point(20, 85);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.Size = new System.Drawing.Size(125, 26);
            this.txtQuantidade.TabIndex = 3;
            this.txtQuantidade.Text = "1";
            this.txtQuantidade.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQuantidade.TextChanged += new System.EventHandler(this.txtCalculo_TextChanged);
            // 
            // lblQuantidade
            // 
            this.lblQuantidade.AutoSize = true;
            this.lblQuantidade.Location = new System.Drawing.Point(16, 63);
            this.lblQuantidade.Name = "lblQuantidade";
            this.lblQuantidade.Size = new System.Drawing.Size(103, 18);
            this.lblQuantidade.TabIndex = 2;
            this.lblQuantidade.Text = "Quantidade:";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(115, 26);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(615, 26);
            this.txtDescricao.TabIndex = 1;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new System.Drawing.Point(16, 29);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(93, 18);
            this.lblDescricao.TabIndex = 0;
            this.lblDescricao.Text = "Descrição:";
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnAdicionar.FlatAppearance.BorderSize = 0;
            this.btnAdicionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdicionar.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdicionar.ForeColor = System.Drawing.Color.White;
            this.btnAdicionar.Location = new System.Drawing.Point(23, 300);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(125, 35);
            this.btnAdicionar.TabIndex = 4;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.UseVisualStyleBackColor = false;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(160, 300);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(125, 35);
            this.btnEditar.TabIndex = 5;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnExcluir.ForeColor = System.Drawing.Color.White;
            this.btnExcluir.Location = new System.Drawing.Point(298, 300);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(125, 35);
            this.btnExcluir.TabIndex = 6;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.Color.Gray;
            this.btnLimpar.FlatAppearance.BorderSize = 0;
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpar.ForeColor = System.Drawing.Color.White;
            this.btnLimpar.Location = new System.Drawing.Point(435, 300);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(125, 35);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.btnSair.FlatAppearance.BorderSize = 0;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(708, 300);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(125, 35);
            this.btnSair.TabIndex = 8;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // dgvServicos
            // 
            this.dgvServicos.AllowUserToAddRows = false;
            this.dgvServicos.AllowUserToDeleteRows = false;
            this.dgvServicos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServicos.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvServicos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicos.EnableHeadersVisualStyles = false;
            this.dgvServicos.Location = new System.Drawing.Point(23, 350);
            this.dgvServicos.MultiSelect = false;
            this.dgvServicos.Name = "dgvServicos";
            this.dgvServicos.ReadOnly = true;
            this.dgvServicos.RowHeadersWidth = 30;
            this.dgvServicos.RowTemplate.Height = 24;
            this.dgvServicos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServicos.Size = new System.Drawing.Size(810, 210);
            this.dgvServicos.TabIndex = 9;
            this.dgvServicos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServicos_CellClick);
            // 
            // lblTotalOSTexto
            // 
            this.lblTotalOSTexto.AutoSize = true;
            this.lblTotalOSTexto.Font = new System.Drawing.Font("Lucida Bright", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalOSTexto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTotalOSTexto.Location = new System.Drawing.Point(460, 575);
            this.lblTotalOSTexto.Name = "lblTotalOSTexto";
            this.lblTotalOSTexto.Size = new System.Drawing.Size(187, 22);
            this.lblTotalOSTexto.TabIndex = 10;
            this.lblTotalOSTexto.Text = "Valor Total da OS:";
            // 
            // lblTotalOS
            // 
            this.lblTotalOS.AutoSize = true;
            this.lblTotalOS.Font = new System.Drawing.Font("Lucida Bright", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.lblTotalOS.Location = new System.Drawing.Point(654, 575);
            this.lblTotalOS.Name = "lblTotalOS";
            this.lblTotalOS.Size = new System.Drawing.Size(83, 23);
            this.lblTotalOS.TabIndex = 11;
            this.lblTotalOS.Text = "R$ 0,00";
            // 
            // ServicosOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(855, 620);
            this.Controls.Add(this.lblTotalOS);
            this.Controls.Add(this.lblTotalOSTexto);
            this.Controls.Add(this.dgvServicos);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.gbItemServico);
            this.Controls.Add(this.gbOS);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ServicosOS";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Serviços e Custos da Ordem de Serviço";
            this.Load += new System.EventHandler(this.ServicosOS_Load);
            this.gbOS.ResumeLayout(false);
            this.gbOS.PerformLayout();
            this.gbItemServico.ResumeLayout(false);
            this.gbItemServico.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox gbOS;
        private System.Windows.Forms.Label lblNumeroOS;
        private System.Windows.Forms.TextBox txtIdOS;
        private System.Windows.Forms.Button btnCarregarOS;
        private System.Windows.Forms.Label lblStatusTexto;
        private System.Windows.Forms.Label lblStatusOS;
        private System.Windows.Forms.GroupBox gbItemServico;
        private System.Windows.Forms.Label lblDescricao;
        public System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Label lblQuantidade;
        public System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Label lblPrecoUnitario;
        public System.Windows.Forms.TextBox txtPrecoUnitario;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblDesconto;
        public System.Windows.Forms.TextBox txtDesconto;
        private System.Windows.Forms.Label lblTotalItem;
        private System.Windows.Forms.TextBox txtTotalItem;
        private System.Windows.Forms.TextBox txtIdItem;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.DataGridView dgvServicos;
        private System.Windows.Forms.Label lblTotalOSTexto;
        private System.Windows.Forms.Label lblTotalOS;
    }
}

