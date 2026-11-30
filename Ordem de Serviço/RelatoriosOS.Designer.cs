namespace SIGOS.Forms
{
    partial class RelatoriosOS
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.tabRelatorios = new System.Windows.Forms.TabControl();
            this.tabPesquisa = new System.Windows.Forms.TabPage();
            this.btnExportarPesquisa = new System.Windows.Forms.Button();
            this.lblTotalPesquisa = new System.Windows.Forms.Label();
            this.dgvPesquisaOS = new System.Windows.Forms.DataGridView();
            this.gbFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimparFiltros = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatusFiltro = new System.Windows.Forms.Label();
            this.txtFiltroTecnico = new System.Windows.Forms.TextBox();
            this.lblTecnicoFiltro = new System.Windows.Forms.Label();
            this.txtFiltroCliente = new System.Windows.Forms.TextBox();
            this.lblClienteFiltro = new System.Windows.Forms.Label();
            this.dtpFim = new System.Windows.Forms.DateTimePicker();
            this.lblDataFim = new System.Windows.Forms.Label();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.lblDataInicio = new System.Windows.Forms.Label();
            this.chkFiltrarData = new System.Windows.Forms.CheckBox();
            this.tabFaturamento = new System.Windows.Forms.TabPage();
            this.btnExportarFaturamento = new System.Windows.Forms.Button();
            this.lblTotalFaturamento = new System.Windows.Forms.Label();
            this.dgvFaturamento = new System.Windows.Forms.DataGridView();
            this.gbFiltroFaturamento = new System.Windows.Forms.GroupBox();
            this.btnGerarFaturamento = new System.Windows.Forms.Button();
            this.dtpFimFat = new System.Windows.Forms.DateTimePicker();
            this.lblDataFimFat = new System.Windows.Forms.Label();
            this.dtpInicioFat = new System.Windows.Forms.DateTimePicker();
            this.lblDataInicioFat = new System.Windows.Forms.Label();
            this.chkFiltrarDataFat = new System.Windows.Forms.CheckBox();
            this.tabPendentes = new System.Windows.Forms.TabPage();
            this.btnExportarPendentes = new System.Windows.Forms.Button();
            this.lblTotalPendentes = new System.Windows.Forms.Label();
            this.btnAtualizarPendentes = new System.Windows.Forms.Button();
            this.dgvPendentes = new System.Windows.Forms.DataGridView();
            this.tabEquipamentos = new System.Windows.Forms.TabPage();
            this.btnExportarEquipamentos = new System.Windows.Forms.Button();
            this.lblTotalEquipamentos = new System.Windows.Forms.Label();
            this.btnAtualizarEquipamentos = new System.Windows.Forms.Button();
            this.dgvEquipamentos = new System.Windows.Forms.DataGridView();
            this.tabRelatorios.SuspendLayout();
            this.tabPesquisa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPesquisaOS)).BeginInit();
            this.gbFiltros.SuspendLayout();
            this.tabFaturamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaturamento)).BeginInit();
            this.gbFiltroFaturamento.SuspendLayout();
            this.tabPendentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendentes)).BeginInit();
            this.tabEquipamentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipamentos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(354, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Consultas e Relatórios";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(168)))), ((int)(((byte)(148)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(509, 18);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Pesquisa avancada de ordens de servico e relatorios operacionais";
            this.lblSubtitulo.Click += new System.EventHandler(this.lblSubtitulo_Click);
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.btnVoltar.FlatAppearance.BorderSize = 0;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnVoltar.ForeColor = System.Drawing.Color.White;
            this.btnVoltar.Location = new System.Drawing.Point(790, 15);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(100, 32);
            this.btnVoltar.TabIndex = 2;
            this.btnVoltar.Text = "Sair";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // tabRelatorios
            // 
            this.tabRelatorios.Controls.Add(this.tabPesquisa);
            this.tabRelatorios.Controls.Add(this.tabFaturamento);
            this.tabRelatorios.Controls.Add(this.tabPendentes);
            this.tabRelatorios.Controls.Add(this.tabEquipamentos);
            this.tabRelatorios.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabRelatorios.Location = new System.Drawing.Point(20, 75);
            this.tabRelatorios.Name = "tabRelatorios";
            this.tabRelatorios.SelectedIndex = 0;
            this.tabRelatorios.Size = new System.Drawing.Size(870, 535);
            this.tabRelatorios.TabIndex = 3;
            // 
            // tabPesquisa
            // 
            this.tabPesquisa.Controls.Add(this.btnExportarPesquisa);
            this.tabPesquisa.Controls.Add(this.lblTotalPesquisa);
            this.tabPesquisa.Controls.Add(this.dgvPesquisaOS);
            this.tabPesquisa.Controls.Add(this.gbFiltros);
            this.tabPesquisa.Location = new System.Drawing.Point(4, 27);
            this.tabPesquisa.Name = "tabPesquisa";
            this.tabPesquisa.Padding = new System.Windows.Forms.Padding(3);
            this.tabPesquisa.Size = new System.Drawing.Size(862, 504);
            this.tabPesquisa.TabIndex = 0;
            this.tabPesquisa.Text = "Pesquisa de OS";
            this.tabPesquisa.UseVisualStyleBackColor = true;
            // 
            // btnExportarPesquisa
            // 
            this.btnExportarPesquisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.btnExportarPesquisa.FlatAppearance.BorderSize = 0;
            this.btnExportarPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarPesquisa.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarPesquisa.ForeColor = System.Drawing.Color.White;
            this.btnExportarPesquisa.Location = new System.Drawing.Point(710, 460);
            this.btnExportarPesquisa.Name = "btnExportarPesquisa";
            this.btnExportarPesquisa.Size = new System.Drawing.Size(135, 32);
            this.btnExportarPesquisa.TabIndex = 3;
            this.btnExportarPesquisa.Text = "Exportar CSV";
            this.btnExportarPesquisa.UseVisualStyleBackColor = false;
            this.btnExportarPesquisa.Click += new System.EventHandler(this.btnExportarPesquisa_Click);
            // 
            // lblTotalPesquisa
            // 
            this.lblTotalPesquisa.AutoSize = true;
            this.lblTotalPesquisa.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPesquisa.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalPesquisa.Location = new System.Drawing.Point(15, 466);
            this.lblTotalPesquisa.Name = "lblTotalPesquisa";
            this.lblTotalPesquisa.Size = new System.Drawing.Size(190, 19);
            this.lblTotalPesquisa.TabIndex = 2;
            this.lblTotalPesquisa.Text = "Total de Registros: 0";
            // 
            // dgvPesquisaOS
            // 
            this.dgvPesquisaOS.AllowUserToAddRows = false;
            this.dgvPesquisaOS.AllowUserToDeleteRows = false;
            this.dgvPesquisaOS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPesquisaOS.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPesquisaOS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPesquisaOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPesquisaOS.EnableHeadersVisualStyles = false;
            this.dgvPesquisaOS.Location = new System.Drawing.Point(15, 140);
            this.dgvPesquisaOS.MultiSelect = false;
            this.dgvPesquisaOS.Name = "dgvPesquisaOS";
            this.dgvPesquisaOS.ReadOnly = true;
            this.dgvPesquisaOS.RowHeadersWidth = 25;
            this.dgvPesquisaOS.RowTemplate.Height = 24;
            this.dgvPesquisaOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPesquisaOS.Size = new System.Drawing.Size(830, 310);
            this.dgvPesquisaOS.TabIndex = 1;
            // 
            // gbFiltros
            // 
            this.gbFiltros.Controls.Add(this.btnLimparFiltros);
            this.gbFiltros.Controls.Add(this.btnFiltrar);
            this.gbFiltros.Controls.Add(this.cbStatus);
            this.gbFiltros.Controls.Add(this.lblStatusFiltro);
            this.gbFiltros.Controls.Add(this.txtFiltroTecnico);
            this.gbFiltros.Controls.Add(this.lblTecnicoFiltro);
            this.gbFiltros.Controls.Add(this.txtFiltroCliente);
            this.gbFiltros.Controls.Add(this.lblClienteFiltro);
            this.gbFiltros.Controls.Add(this.dtpFim);
            this.gbFiltros.Controls.Add(this.lblDataFim);
            this.gbFiltros.Controls.Add(this.dtpInicio);
            this.gbFiltros.Controls.Add(this.lblDataInicio);
            this.gbFiltros.Controls.Add(this.chkFiltrarData);
            this.gbFiltros.Location = new System.Drawing.Point(15, 10);
            this.gbFiltros.Name = "gbFiltros";
            this.gbFiltros.Size = new System.Drawing.Size(830, 120);
            this.gbFiltros.TabIndex = 0;
            this.gbFiltros.TabStop = false;
            this.gbFiltros.Text = "Filtros de Pesquisa";
            // 
            // btnLimparFiltros
            // 
            this.btnLimparFiltros.BackColor = System.Drawing.Color.Gray;
            this.btnLimparFiltros.FlatAppearance.BorderSize = 0;
            this.btnLimparFiltros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimparFiltros.Font = new System.Drawing.Font("Lucida Bright", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLimparFiltros.ForeColor = System.Drawing.Color.White;
            this.btnLimparFiltros.Location = new System.Drawing.Point(710, 72);
            this.btnLimparFiltros.Name = "btnLimparFiltros";
            this.btnLimparFiltros.Size = new System.Drawing.Size(105, 32);
            this.btnLimparFiltros.TabIndex = 12;
            this.btnLimparFiltros.Text = "Limpar";
            this.btnLimparFiltros.UseVisualStyleBackColor = false;
            this.btnLimparFiltros.Click += new System.EventHandler(this.btnLimparFiltros_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnFiltrar.FlatAppearance.BorderSize = 0;
            this.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrar.Font = new System.Drawing.Font("Lucida Bright", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(710, 30);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(105, 32);
            this.btnFiltrar.TabIndex = 11;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "TODOS",
            "ABERTA",
            "EM ANDAMENTO",
            "CONCLUIDA",
            "CANCELADA"});
            this.cbStatus.Location = new System.Drawing.Point(525, 75);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(165, 26);
            this.cbStatus.TabIndex = 10;
            // 
            // lblStatusFiltro
            // 
            this.lblStatusFiltro.AutoSize = true;
            this.lblStatusFiltro.Location = new System.Drawing.Point(460, 78);
            this.lblStatusFiltro.Name = "lblStatusFiltro";
            this.lblStatusFiltro.Size = new System.Drawing.Size(62, 18);
            this.lblStatusFiltro.TabIndex = 9;
            this.lblStatusFiltro.Text = "Status:";
            // 
            // txtFiltroTecnico
            // 
            this.txtFiltroTecnico.Location = new System.Drawing.Point(300, 75);
            this.txtFiltroTecnico.Name = "txtFiltroTecnico";
            this.txtFiltroTecnico.Size = new System.Drawing.Size(140, 26);
            this.txtFiltroTecnico.TabIndex = 8;
            // 
            // lblTecnicoFiltro
            // 
            this.lblTecnicoFiltro.AutoSize = true;
            this.lblTecnicoFiltro.Location = new System.Drawing.Point(220, 78);
            this.lblTecnicoFiltro.Name = "lblTecnicoFiltro";
            this.lblTecnicoFiltro.Size = new System.Drawing.Size(75, 18);
            this.lblTecnicoFiltro.TabIndex = 7;
            this.lblTecnicoFiltro.Text = "Técnico:";
            // 
            // txtFiltroCliente
            // 
            this.txtFiltroCliente.Location = new System.Drawing.Point(80, 75);
            this.txtFiltroCliente.Name = "txtFiltroCliente";
            this.txtFiltroCliente.Size = new System.Drawing.Size(130, 26);
            this.txtFiltroCliente.TabIndex = 6;
            // 
            // lblClienteFiltro
            // 
            this.lblClienteFiltro.AutoSize = true;
            this.lblClienteFiltro.Location = new System.Drawing.Point(10, 78);
            this.lblClienteFiltro.Name = "lblClienteFiltro";
            this.lblClienteFiltro.Size = new System.Drawing.Size(67, 18);
            this.lblClienteFiltro.TabIndex = 5;
            this.lblClienteFiltro.Text = "Cliente:";
            // 
            // dtpFim
            // 
            this.dtpFim.Enabled = false;
            this.dtpFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFim.Location = new System.Drawing.Point(490, 32);
            this.dtpFim.Name = "dtpFim";
            this.dtpFim.Size = new System.Drawing.Size(130, 26);
            this.dtpFim.TabIndex = 4;
            // 
            // lblDataFim
            // 
            this.lblDataFim.AutoSize = true;
            this.lblDataFim.Location = new System.Drawing.Point(400, 35);
            this.lblDataFim.Name = "lblDataFim";
            this.lblDataFim.Size = new System.Drawing.Size(82, 18);
            this.lblDataFim.TabIndex = 3;
            this.lblDataFim.Text = "Data Fim:";
            // 
            // dtpInicio
            // 
            this.dtpInicio.Enabled = false;
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicio.Location = new System.Drawing.Point(255, 32);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(130, 26);
            this.dtpInicio.TabIndex = 2;
            // 
            // lblDataInicio
            // 
            this.lblDataInicio.AutoSize = true;
            this.lblDataInicio.Location = new System.Drawing.Point(150, 35);
            this.lblDataInicio.Name = "lblDataInicio";
            this.lblDataInicio.Size = new System.Drawing.Size(97, 18);
            this.lblDataInicio.TabIndex = 1;
            this.lblDataInicio.Text = "Data Início:";
            // 
            // chkFiltrarData
            // 
            this.chkFiltrarData.AutoSize = true;
            this.chkFiltrarData.Location = new System.Drawing.Point(14, 34);
            this.chkFiltrarData.Name = "chkFiltrarData";
            this.chkFiltrarData.Size = new System.Drawing.Size(126, 22);
            this.chkFiltrarData.TabIndex = 0;
            this.chkFiltrarData.Text = "Por Período";
            this.chkFiltrarData.UseVisualStyleBackColor = true;
            this.chkFiltrarData.CheckedChanged += new System.EventHandler(this.chkFiltrarData_CheckedChanged);
            // 
            // tabFaturamento
            // 
            this.tabFaturamento.Controls.Add(this.btnExportarFaturamento);
            this.tabFaturamento.Controls.Add(this.lblTotalFaturamento);
            this.tabFaturamento.Controls.Add(this.dgvFaturamento);
            this.tabFaturamento.Controls.Add(this.gbFiltroFaturamento);
            this.tabFaturamento.Location = new System.Drawing.Point(4, 27);
            this.tabFaturamento.Name = "tabFaturamento";
            this.tabFaturamento.Padding = new System.Windows.Forms.Padding(3);
            this.tabFaturamento.Size = new System.Drawing.Size(862, 504);
            this.tabFaturamento.TabIndex = 1;
            this.tabFaturamento.Text = "Faturamento Previsto";
            this.tabFaturamento.UseVisualStyleBackColor = true;
            // 
            // btnExportarFaturamento
            // 
            this.btnExportarFaturamento.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnExportarFaturamento.FlatAppearance.BorderSize = 0;
            this.btnExportarFaturamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarFaturamento.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarFaturamento.ForeColor = System.Drawing.Color.White;
            this.btnExportarFaturamento.Location = new System.Drawing.Point(710, 460);
            this.btnExportarFaturamento.Name = "btnExportarFaturamento";
            this.btnExportarFaturamento.Size = new System.Drawing.Size(135, 32);
            this.btnExportarFaturamento.TabIndex = 6;
            this.btnExportarFaturamento.Text = "Exportar CSV";
            this.btnExportarFaturamento.UseVisualStyleBackColor = false;
            this.btnExportarFaturamento.Click += new System.EventHandler(this.btnExportarFaturamento_Click);
            // 
            // lblTotalFaturamento
            // 
            this.lblTotalFaturamento.AutoSize = true;
            this.lblTotalFaturamento.Font = new System.Drawing.Font("Lucida Bright", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalFaturamento.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalFaturamento.Location = new System.Drawing.Point(15, 466);
            this.lblTotalFaturamento.Name = "lblTotalFaturamento";
            this.lblTotalFaturamento.Size = new System.Drawing.Size(291, 22);
            this.lblTotalFaturamento.TabIndex = 5;
            this.lblTotalFaturamento.Text = "Total Previsto: R$ 0,00 (0 OS)";
            // 
            // dgvFaturamento
            // 
            this.dgvFaturamento.AllowUserToAddRows = false;
            this.dgvFaturamento.AllowUserToDeleteRows = false;
            this.dgvFaturamento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFaturamento.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Lucida Bright", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvFaturamento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFaturamento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaturamento.EnableHeadersVisualStyles = false;
            this.dgvFaturamento.Location = new System.Drawing.Point(15, 95);
            this.dgvFaturamento.MultiSelect = false;
            this.dgvFaturamento.Name = "dgvFaturamento";
            this.dgvFaturamento.ReadOnly = true;
            this.dgvFaturamento.RowHeadersWidth = 25;
            this.dgvFaturamento.RowTemplate.Height = 24;
            this.dgvFaturamento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFaturamento.Size = new System.Drawing.Size(830, 355);
            this.dgvFaturamento.TabIndex = 4;
            // 
            // gbFiltroFaturamento
            // 
            this.gbFiltroFaturamento.Controls.Add(this.btnGerarFaturamento);
            this.gbFiltroFaturamento.Controls.Add(this.dtpFimFat);
            this.gbFiltroFaturamento.Controls.Add(this.lblDataFimFat);
            this.gbFiltroFaturamento.Controls.Add(this.dtpInicioFat);
            this.gbFiltroFaturamento.Controls.Add(this.lblDataInicioFat);
            this.gbFiltroFaturamento.Controls.Add(this.chkFiltrarDataFat);
            this.gbFiltroFaturamento.Location = new System.Drawing.Point(15, 10);
            this.gbFiltroFaturamento.Name = "gbFiltroFaturamento";
            this.gbFiltroFaturamento.Size = new System.Drawing.Size(830, 75);
            this.gbFiltroFaturamento.TabIndex = 0;
            this.gbFiltroFaturamento.TabStop = false;
            this.gbFiltroFaturamento.Text = "Filtro por Período (Apenas OS não canceladas)";
            // 
            // btnGerarFaturamento
            // 
            this.btnGerarFaturamento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnGerarFaturamento.FlatAppearance.BorderSize = 0;
            this.btnGerarFaturamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGerarFaturamento.Font = new System.Drawing.Font("Lucida Bright", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGerarFaturamento.ForeColor = System.Drawing.Color.White;
            this.btnGerarFaturamento.Location = new System.Drawing.Point(665, 27);
            this.btnGerarFaturamento.Name = "btnGerarFaturamento";
            this.btnGerarFaturamento.Size = new System.Drawing.Size(150, 32);
            this.btnGerarFaturamento.TabIndex = 5;
            this.btnGerarFaturamento.Text = "Gerar Relatório";
            this.btnGerarFaturamento.UseVisualStyleBackColor = false;
            this.btnGerarFaturamento.Click += new System.EventHandler(this.btnGerarFaturamento_Click);
            // 
            // dtpFimFat
            // 
            this.dtpFimFat.Enabled = false;
            this.dtpFimFat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFimFat.Location = new System.Drawing.Point(510, 30);
            this.dtpFimFat.Name = "dtpFimFat";
            this.dtpFimFat.Size = new System.Drawing.Size(130, 26);
            this.dtpFimFat.TabIndex = 4;
            // 
            // lblDataFimFat
            // 
            this.lblDataFimFat.AutoSize = true;
            this.lblDataFimFat.Location = new System.Drawing.Point(420, 33);
            this.lblDataFimFat.Name = "lblDataFimFat";
            this.lblDataFimFat.Size = new System.Drawing.Size(82, 18);
            this.lblDataFimFat.TabIndex = 3;
            this.lblDataFimFat.Text = "Data Fim:";
            // 
            // dtpInicioFat
            // 
            this.dtpInicioFat.Enabled = false;
            this.dtpInicioFat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicioFat.Location = new System.Drawing.Point(275, 30);
            this.dtpInicioFat.Name = "dtpInicioFat";
            this.dtpInicioFat.Size = new System.Drawing.Size(130, 26);
            this.dtpInicioFat.TabIndex = 2;
            // 
            // lblDataInicioFat
            // 
            this.lblDataInicioFat.AutoSize = true;
            this.lblDataInicioFat.Location = new System.Drawing.Point(170, 33);
            this.lblDataInicioFat.Name = "lblDataInicioFat";
            this.lblDataInicioFat.Size = new System.Drawing.Size(97, 18);
            this.lblDataInicioFat.TabIndex = 1;
            this.lblDataInicioFat.Text = "Data Início:";
            // 
            // chkFiltrarDataFat
            // 
            this.chkFiltrarDataFat.AutoSize = true;
            this.chkFiltrarDataFat.Location = new System.Drawing.Point(20, 32);
            this.chkFiltrarDataFat.Name = "chkFiltrarDataFat";
            this.chkFiltrarDataFat.Size = new System.Drawing.Size(128, 22);
            this.chkFiltrarDataFat.TabIndex = 0;
            this.chkFiltrarDataFat.Text = "Filtrar Datas";
            this.chkFiltrarDataFat.UseVisualStyleBackColor = true;
            this.chkFiltrarDataFat.CheckedChanged += new System.EventHandler(this.chkFiltrarDataFat_CheckedChanged);
            // 
            // tabPendentes
            // 
            this.tabPendentes.Controls.Add(this.btnExportarPendentes);
            this.tabPendentes.Controls.Add(this.lblTotalPendentes);
            this.tabPendentes.Controls.Add(this.btnAtualizarPendentes);
            this.tabPendentes.Controls.Add(this.dgvPendentes);
            this.tabPendentes.Location = new System.Drawing.Point(4, 27);
            this.tabPendentes.Name = "tabPendentes";
            this.tabPendentes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPendentes.Size = new System.Drawing.Size(862, 504);
            this.tabPendentes.TabIndex = 2;
            this.tabPendentes.Text = "Serviços Pendentes";
            this.tabPendentes.UseVisualStyleBackColor = true;
            // 
            // btnExportarPendentes
            // 
            this.btnExportarPendentes.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnExportarPendentes.FlatAppearance.BorderSize = 0;
            this.btnExportarPendentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarPendentes.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarPendentes.ForeColor = System.Drawing.Color.White;
            this.btnExportarPendentes.Location = new System.Drawing.Point(710, 460);
            this.btnExportarPendentes.Name = "btnExportarPendentes";
            this.btnExportarPendentes.Size = new System.Drawing.Size(135, 32);
            this.btnExportarPendentes.TabIndex = 7;
            this.btnExportarPendentes.Text = "Exportar CSV";
            this.btnExportarPendentes.UseVisualStyleBackColor = false;
            this.btnExportarPendentes.Click += new System.EventHandler(this.btnExportarPendentes_Click);
            // 
            // lblTotalPendentes
            // 
            this.lblTotalPendentes.AutoSize = true;
            this.lblTotalPendentes.Font = new System.Drawing.Font("Lucida Bright", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPendentes.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalPendentes.Location = new System.Drawing.Point(15, 466);
            this.lblTotalPendentes.Name = "lblTotalPendentes";
            this.lblTotalPendentes.Size = new System.Drawing.Size(302, 20);
            this.lblTotalPendentes.TabIndex = 6;
            this.lblTotalPendentes.Text = "OS Pendentes: 0 | Total: R$ 0,00";
            // 
            // btnAtualizarPendentes
            // 
            this.btnAtualizarPendentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnAtualizarPendentes.FlatAppearance.BorderSize = 0;
            this.btnAtualizarPendentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizarPendentes.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizarPendentes.ForeColor = System.Drawing.Color.White;
            this.btnAtualizarPendentes.Location = new System.Drawing.Point(15, 15);
            this.btnAtualizarPendentes.Name = "btnAtualizarPendentes";
            this.btnAtualizarPendentes.Size = new System.Drawing.Size(160, 32);
            this.btnAtualizarPendentes.TabIndex = 5;
            this.btnAtualizarPendentes.Text = "Atualizar Lista";
            this.btnAtualizarPendentes.UseVisualStyleBackColor = false;
            this.btnAtualizarPendentes.Click += new System.EventHandler(this.btnAtualizarPendentes_Click);
            // 
            // dgvPendentes
            // 
            this.dgvPendentes.AllowUserToAddRows = false;
            this.dgvPendentes.AllowUserToDeleteRows = false;
            this.dgvPendentes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendentes.BackgroundColor = System.Drawing.Color.White;
            this.dgvPendentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPendentes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendentes.EnableHeadersVisualStyles = false;
            this.dgvPendentes.Location = new System.Drawing.Point(15, 55);
            this.dgvPendentes.MultiSelect = false;
            this.dgvPendentes.Name = "dgvPendentes";
            this.dgvPendentes.ReadOnly = true;
            this.dgvPendentes.RowHeadersWidth = 25;
            this.dgvPendentes.RowTemplate.Height = 24;
            this.dgvPendentes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendentes.Size = new System.Drawing.Size(830, 395);
            this.dgvPendentes.TabIndex = 4;
            // 
            // tabEquipamentos
            // 
            this.tabEquipamentos.Controls.Add(this.btnExportarEquipamentos);
            this.tabEquipamentos.Controls.Add(this.lblTotalEquipamentos);
            this.tabEquipamentos.Controls.Add(this.btnAtualizarEquipamentos);
            this.tabEquipamentos.Controls.Add(this.dgvEquipamentos);
            this.tabEquipamentos.Location = new System.Drawing.Point(4, 27);
            this.tabEquipamentos.Name = "tabEquipamentos";
            this.tabEquipamentos.Padding = new System.Windows.Forms.Padding(3);
            this.tabEquipamentos.Size = new System.Drawing.Size(862, 504);
            this.tabEquipamentos.TabIndex = 3;
            this.tabEquipamentos.Text = "Equipamentos em Manutenção";
            this.tabEquipamentos.UseVisualStyleBackColor = true;
            // 
            // btnExportarEquipamentos
            // 
            this.btnExportarEquipamentos.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnExportarEquipamentos.FlatAppearance.BorderSize = 0;
            this.btnExportarEquipamentos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarEquipamentos.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarEquipamentos.ForeColor = System.Drawing.Color.White;
            this.btnExportarEquipamentos.Location = new System.Drawing.Point(710, 460);
            this.btnExportarEquipamentos.Name = "btnExportarEquipamentos";
            this.btnExportarEquipamentos.Size = new System.Drawing.Size(135, 32);
            this.btnExportarEquipamentos.TabIndex = 8;
            this.btnExportarEquipamentos.Text = "Exportar CSV";
            this.btnExportarEquipamentos.UseVisualStyleBackColor = false;
            this.btnExportarEquipamentos.Click += new System.EventHandler(this.btnExportarEquipamentos_Click);
            // 
            // lblTotalEquipamentos
            // 
            this.lblTotalEquipamentos.AutoSize = true;
            this.lblTotalEquipamentos.Font = new System.Drawing.Font("Lucida Bright", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalEquipamentos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(74)))), ((int)(((byte)(55)))));
            this.lblTotalEquipamentos.Location = new System.Drawing.Point(15, 466);
            this.lblTotalEquipamentos.Name = "lblTotalEquipamentos";
            this.lblTotalEquipamentos.Size = new System.Drawing.Size(313, 20);
            this.lblTotalEquipamentos.TabIndex = 7;
            this.lblTotalEquipamentos.Text = "Equipamentos em Manutencao: 0";
            // 
            // btnAtualizarEquipamentos
            // 
            this.btnAtualizarEquipamentos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(145)))), ((int)(((byte)(98)))));
            this.btnAtualizarEquipamentos.FlatAppearance.BorderSize = 0;
            this.btnAtualizarEquipamentos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizarEquipamentos.Font = new System.Drawing.Font("Lucida Bright", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizarEquipamentos.ForeColor = System.Drawing.Color.White;
            this.btnAtualizarEquipamentos.Location = new System.Drawing.Point(15, 15);
            this.btnAtualizarEquipamentos.Name = "btnAtualizarEquipamentos";
            this.btnAtualizarEquipamentos.Size = new System.Drawing.Size(160, 32);
            this.btnAtualizarEquipamentos.TabIndex = 6;
            this.btnAtualizarEquipamentos.Text = "Atualizar Lista";
            this.btnAtualizarEquipamentos.UseVisualStyleBackColor = false;
            this.btnAtualizarEquipamentos.Click += new System.EventHandler(this.btnAtualizarEquipamentos_Click);
            // 
            // dgvEquipamentos
            // 
            this.dgvEquipamentos.AllowUserToAddRows = false;
            this.dgvEquipamentos.AllowUserToDeleteRows = false;
            this.dgvEquipamentos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipamentos.BackgroundColor = System.Drawing.Color.White;
            this.dgvEquipamentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEquipamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipamentos.EnableHeadersVisualStyles = false;
            this.dgvEquipamentos.Location = new System.Drawing.Point(15, 55);
            this.dgvEquipamentos.MultiSelect = false;
            this.dgvEquipamentos.Name = "dgvEquipamentos";
            this.dgvEquipamentos.ReadOnly = true;
            this.dgvEquipamentos.RowHeadersWidth = 25;
            this.dgvEquipamentos.RowTemplate.Height = 24;
            this.dgvEquipamentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipamentos.Size = new System.Drawing.Size(830, 395);
            this.dgvEquipamentos.TabIndex = 5;
            // 
            // RelatoriosOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(121)))), ((int)(((byte)(93)))));
            this.ClientSize = new System.Drawing.Size(910, 625);
            this.Controls.Add(this.tabRelatorios);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RelatoriosOS";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultas e Relatórios do SIGOS";
            this.Load += new System.EventHandler(this.RelatoriosOS_Load);
            this.tabRelatorios.ResumeLayout(false);
            this.tabPesquisa.ResumeLayout(false);
            this.tabPesquisa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPesquisaOS)).EndInit();
            this.gbFiltros.ResumeLayout(false);
            this.gbFiltros.PerformLayout();
            this.tabFaturamento.ResumeLayout(false);
            this.tabFaturamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaturamento)).EndInit();
            this.gbFiltroFaturamento.ResumeLayout(false);
            this.gbFiltroFaturamento.PerformLayout();
            this.tabPendentes.ResumeLayout(false);
            this.tabPendentes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendentes)).EndInit();
            this.tabEquipamentos.ResumeLayout(false);
            this.tabEquipamentos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipamentos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.TabControl tabRelatorios;
        private System.Windows.Forms.TabPage tabPesquisa;
        private System.Windows.Forms.TabPage tabFaturamento;
        private System.Windows.Forms.TabPage tabPendentes;
        private System.Windows.Forms.TabPage tabEquipamentos;
        private System.Windows.Forms.GroupBox gbFiltros;
        public System.Windows.Forms.CheckBox chkFiltrarData;
        public System.Windows.Forms.DateTimePicker dtpFim;
        private System.Windows.Forms.Label lblDataFim;
        public System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Label lblDataInicio;
        public System.Windows.Forms.TextBox txtFiltroCliente;
        private System.Windows.Forms.Label lblClienteFiltro;
        public System.Windows.Forms.TextBox txtFiltroTecnico;
        private System.Windows.Forms.Label lblTecnicoFiltro;
        public System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblStatusFiltro;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimparFiltros;
        private System.Windows.Forms.DataGridView dgvPesquisaOS;
        private System.Windows.Forms.Label lblTotalPesquisa;
        private System.Windows.Forms.Button btnExportarPesquisa;
        private System.Windows.Forms.GroupBox gbFiltroFaturamento;
        public System.Windows.Forms.CheckBox chkFiltrarDataFat;
        public System.Windows.Forms.DateTimePicker dtpFimFat;
        private System.Windows.Forms.Label lblDataFimFat;
        public System.Windows.Forms.DateTimePicker dtpInicioFat;
        private System.Windows.Forms.Label lblDataInicioFat;
        private System.Windows.Forms.Button btnGerarFaturamento;
        private System.Windows.Forms.DataGridView dgvFaturamento;
        private System.Windows.Forms.Label lblTotalFaturamento;
        private System.Windows.Forms.Button btnExportarFaturamento;
        private System.Windows.Forms.DataGridView dgvPendentes;
        private System.Windows.Forms.Button btnAtualizarPendentes;
        private System.Windows.Forms.Label lblTotalPendentes;
        private System.Windows.Forms.Button btnExportarPendentes;
        private System.Windows.Forms.DataGridView dgvEquipamentos;
        private System.Windows.Forms.Button btnAtualizarEquipamentos;
        private System.Windows.Forms.Label lblTotalEquipamentos;
        private System.Windows.Forms.Button btnExportarEquipamentos;
    }
}

