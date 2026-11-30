
namespace SIGOS.Forms
{
    partial class ExecucaoOS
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
            this.bBuscar = new System.Windows.Forms.Button();
            this.bSalvar = new System.Windows.Forms.Button();
            this.bVoltar = new System.Windows.Forms.Button();
            this.lblExecNdaOS = new System.Windows.Forms.Label();
            this.tbExecNumero = new System.Windows.Forms.TextBox();
            this.lblExecClienteOS = new System.Windows.Forms.Label();
            this.tbExecCliente = new System.Windows.Forms.TextBox();
            this.lblExecEquipamentoOS = new System.Windows.Forms.Label();
            this.tbExecEquipamento = new System.Windows.Forms.TextBox();
            this.lblExecTecnicosOS = new System.Windows.Forms.Label();
            this.cbExecTecnico = new System.Windows.Forms.ComboBox();
            this.lblExecDiagnosticoOS = new System.Windows.Forms.Label();
            this.tbExecDiagnostico = new System.Windows.Forms.TextBox();
            this.lblExecSolucaoOS = new System.Windows.Forms.Label();
            this.tbExecSolucao = new System.Windows.Forms.TextBox();
            this.lblExecStatusOS = new System.Windows.Forms.Label();
            this.cbExecStatus = new System.Windows.Forms.ComboBox();
            this.lblSubtitulo2 = new System.Windows.Forms.Label();
            this.lblExecJustificativaOS = new System.Windows.Forms.Label();
            this.tbExecJustificativa = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // bSalvar
            this.bSalvar.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.bSalvar.FlatAppearance.BorderSize = 0;
            this.bSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bSalvar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.bSalvar.ForeColor = System.Drawing.Color.White;
            this.bSalvar.Location = new System.Drawing.Point(340, 417);
            this.bSalvar.Name = "bSalvar";
            this.bSalvar.Size = new System.Drawing.Size(94, 24);
            this.bSalvar.TabIndex = 49;
            this.bSalvar.Text = "Salvar";
            this.bSalvar.UseVisualStyleBackColor = false;

            // bVoltar
            this.bVoltar.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.bVoltar.FlatAppearance.BorderSize = 0;
            this.bVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bVoltar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.bVoltar.ForeColor = System.Drawing.Color.White;
            this.bVoltar.Location = new System.Drawing.Point(42, 417);
            this.bVoltar.Name = "bVoltar";
            this.bVoltar.Size = new System.Drawing.Size(98, 24);
            this.bVoltar.TabIndex = 50;
            this.bVoltar.Text = "Voltar";
            this.bVoltar.UseVisualStyleBackColor = false;

            // bBuscar
            this.bBuscar.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.bBuscar.FlatAppearance.BorderSize = 0;
            this.bBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bBuscar.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.bBuscar.ForeColor = System.Drawing.Color.White;
            this.bBuscar.Location = new System.Drawing.Point(192, 417);
            this.bBuscar.Name = "bBuscar";
            this.bBuscar.Size = new System.Drawing.Size(94, 24);
            this.bBuscar.TabIndex = 36;
            this.bBuscar.Text = "Buscar";
            this.bBuscar.UseVisualStyleBackColor = false;

            // lblExecNdaOS
            this.lblExecNdaOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecNdaOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecNdaOS.ForeColor = System.Drawing.Color.White;
            this.lblExecNdaOS.Location = new System.Drawing.Point(42, 41);
            this.lblExecNdaOS.Name = "lblExecNdaOS";
            this.lblExecNdaOS.Size = new System.Drawing.Size(178, 24);
            this.lblExecNdaOS.TabIndex = 28;
            this.lblExecNdaOS.Text = "Nº da OS:";
            this.lblExecNdaOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecNumero
            this.tbExecNumero.Location = new System.Drawing.Point(42, 68);
            this.tbExecNumero.Name = "tbExecNumero";
            this.tbExecNumero.Size = new System.Drawing.Size(178, 20);
            this.tbExecNumero.TabIndex = 29;

            // lblExecClienteOS
            this.lblExecClienteOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecClienteOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecClienteOS.ForeColor = System.Drawing.Color.White;
            this.lblExecClienteOS.Location = new System.Drawing.Point(42, 103);
            this.lblExecClienteOS.Name = "lblExecClienteOS";
            this.lblExecClienteOS.Size = new System.Drawing.Size(178, 24);
            this.lblExecClienteOS.TabIndex = 37;
            this.lblExecClienteOS.Text = "Cliente:";
            this.lblExecClienteOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecCliente
            this.tbExecCliente.Location = new System.Drawing.Point(42, 130);
            this.tbExecCliente.Name = "tbExecCliente";
            this.tbExecCliente.ReadOnly = true;
            this.tbExecCliente.Size = new System.Drawing.Size(178, 20);
            this.tbExecCliente.TabIndex = 38;

            // lblExecEquipamentoOS
            this.lblExecEquipamentoOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecEquipamentoOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecEquipamentoOS.ForeColor = System.Drawing.Color.White;
            this.lblExecEquipamentoOS.Location = new System.Drawing.Point(42, 165);
            this.lblExecEquipamentoOS.Name = "lblExecEquipamentoOS";
            this.lblExecEquipamentoOS.Size = new System.Drawing.Size(178, 24);
            this.lblExecEquipamentoOS.TabIndex = 39;
            this.lblExecEquipamentoOS.Text = "Equipamento:";
            this.lblExecEquipamentoOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecEquipamento
            this.tbExecEquipamento.Location = new System.Drawing.Point(42, 192);
            this.tbExecEquipamento.Name = "tbExecEquipamento";
            this.tbExecEquipamento.ReadOnly = true;
            this.tbExecEquipamento.Size = new System.Drawing.Size(178, 20);
            this.tbExecEquipamento.TabIndex = 40;

            // lblExecTecnicosOS
            this.lblExecTecnicosOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecTecnicosOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecTecnicosOS.ForeColor = System.Drawing.Color.White;
            this.lblExecTecnicosOS.Location = new System.Drawing.Point(42, 227);
            this.lblExecTecnicosOS.Name = "lblExecTecnicosOS";
            this.lblExecTecnicosOS.Size = new System.Drawing.Size(178, 24);
            this.lblExecTecnicosOS.TabIndex = 43;
            this.lblExecTecnicosOS.Text = "Tecnicos:";
            this.lblExecTecnicosOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // cbExecTecnico
            this.cbExecTecnico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExecTecnico.FormattingEnabled = true;
            this.cbExecTecnico.Location = new System.Drawing.Point(42, 254);
            this.cbExecTecnico.Name = "cbExecTecnico";
            this.cbExecTecnico.Size = new System.Drawing.Size(178, 21);
            this.cbExecTecnico.TabIndex = 44;

            // lblExecDiagnosticoOS
            this.lblExecDiagnosticoOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecDiagnosticoOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecDiagnosticoOS.ForeColor = System.Drawing.Color.White;
            this.lblExecDiagnosticoOS.Location = new System.Drawing.Point(259, 104);
            this.lblExecDiagnosticoOS.Name = "lblExecDiagnosticoOS";
            this.lblExecDiagnosticoOS.Size = new System.Drawing.Size(175, 23);
            this.lblExecDiagnosticoOS.TabIndex = 45;
            this.lblExecDiagnosticoOS.Text = "Diagnóstico:";
            this.lblExecDiagnosticoOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecDiagnostico
            this.tbExecDiagnostico.Location = new System.Drawing.Point(259, 130);
            this.tbExecDiagnostico.Multiline = true;
            this.tbExecDiagnostico.Name = "tbExecDiagnostico";
            this.tbExecDiagnostico.Size = new System.Drawing.Size(175, 59);
            this.tbExecDiagnostico.TabIndex = 46;

            // lblExecSolucaoOS
            this.lblExecSolucaoOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecSolucaoOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecSolucaoOS.ForeColor = System.Drawing.Color.White;
            this.lblExecSolucaoOS.Location = new System.Drawing.Point(259, 192);
            this.lblExecSolucaoOS.Name = "lblExecSolucaoOS";
            this.lblExecSolucaoOS.Size = new System.Drawing.Size(175, 24);
            this.lblExecSolucaoOS.TabIndex = 47;
            this.lblExecSolucaoOS.Text = "Solução:";
            this.lblExecSolucaoOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecSolucao
            this.tbExecSolucao.Location = new System.Drawing.Point(259, 219);
            this.tbExecSolucao.Multiline = true;
            this.tbExecSolucao.Name = "tbExecSolucao";
            this.tbExecSolucao.Size = new System.Drawing.Size(175, 56);
            this.tbExecSolucao.TabIndex = 48;

            // lblExecStatusOS
            this.lblExecStatusOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecStatusOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecStatusOS.ForeColor = System.Drawing.Color.White;
            this.lblExecStatusOS.Location = new System.Drawing.Point(259, 41);
            this.lblExecStatusOS.Name = "lblExecStatusOS";
            this.lblExecStatusOS.Size = new System.Drawing.Size(175, 24);
            this.lblExecStatusOS.TabIndex = 51;
            this.lblExecStatusOS.Text = "Status:";
            this.lblExecStatusOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // cbExecStatus
            this.cbExecStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExecStatus.FormattingEnabled = true;
            this.cbExecStatus.Items.AddRange(new object[] {
                "ABERTA",
                "EM DIAGNOSTICO",
                "AGUARDANDO APROVACAO",
                "EM EXECUCAO",
                "CONCLUIDA",
                "CANCELADA"
            });
            this.cbExecStatus.Location = new System.Drawing.Point(259, 68);
            this.cbExecStatus.Name = "cbExecStatus";
            this.cbExecStatus.Size = new System.Drawing.Size(175, 21);
            this.cbExecStatus.TabIndex = 52;

            // lblSubtitulo2
            this.lblSubtitulo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo2.ForeColor = System.Drawing.Color.FromArgb(157, 168, 148);
            this.lblSubtitulo2.Location = new System.Drawing.Point(-3, 462);
            this.lblSubtitulo2.Name = "lblSubtitulo2";
            this.lblSubtitulo2.Size = new System.Drawing.Size(500, 38);
            this.lblSubtitulo2.TabIndex = 53;
            this.lblSubtitulo2.Text = "Acesse as funcionalidades do SIGOS de forma rápida, prática e organizada.";
            this.lblSubtitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblExecJustificativaOS
            this.lblExecJustificativaOS.BackColor = System.Drawing.Color.FromArgb(142, 145, 98);
            this.lblExecJustificativaOS.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblExecJustificativaOS.ForeColor = System.Drawing.Color.White;
            this.lblExecJustificativaOS.Location = new System.Drawing.Point(42, 291);
            this.lblExecJustificativaOS.Name = "lblExecJustificativaOS";
            this.lblExecJustificativaOS.Size = new System.Drawing.Size(392, 24);
            this.lblExecJustificativaOS.TabIndex = 54;
            this.lblExecJustificativaOS.Text = "Justificativa:";
            this.lblExecJustificativaOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // tbExecJustificativa
            this.tbExecJustificativa.Location = new System.Drawing.Point(42, 318);
            this.tbExecJustificativa.Multiline = true;
            this.tbExecJustificativa.Name = "tbExecJustificativa";
            this.tbExecJustificativa.Size = new System.Drawing.Size(392, 69);
            this.tbExecJustificativa.TabIndex = 55;

            // ExecucaoOS
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(106, 121, 93);
            this.ClientSize = new System.Drawing.Size(498, 498);

            this.Controls.Add(this.tbExecJustificativa);
            this.Controls.Add(this.lblExecJustificativaOS);
            this.Controls.Add(this.lblSubtitulo2);
            this.Controls.Add(this.cbExecStatus);
            this.Controls.Add(this.lblExecStatusOS);
            this.Controls.Add(this.bVoltar);
            this.Controls.Add(this.bSalvar);
            this.Controls.Add(this.tbExecSolucao);
            this.Controls.Add(this.lblExecSolucaoOS);
            this.Controls.Add(this.tbExecDiagnostico);
            this.Controls.Add(this.lblExecDiagnosticoOS);
            this.Controls.Add(this.cbExecTecnico);
            this.Controls.Add(this.lblExecTecnicosOS);
            this.Controls.Add(this.tbExecEquipamento);
            this.Controls.Add(this.lblExecEquipamentoOS);
            this.Controls.Add(this.tbExecCliente);
            this.Controls.Add(this.lblExecClienteOS);
            this.Controls.Add(this.bBuscar);
            this.Controls.Add(this.tbExecNumero);
            this.Controls.Add(this.lblExecNdaOS);

            this.Name = "ExecucaoOS";
            this.Text = "ExecucaoOS";
            this.Load += new System.EventHandler(this.ExecucaoOS_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        public System.Windows.Forms.Button bBuscar;
        public System.Windows.Forms.Button bSalvar;
        public System.Windows.Forms.Button bVoltar;

        private System.Windows.Forms.Label lblExecNdaOS;
        public System.Windows.Forms.TextBox tbExecNumero;

        private System.Windows.Forms.Label lblExecClienteOS;
        public System.Windows.Forms.TextBox tbExecCliente;

        private System.Windows.Forms.Label lblExecEquipamentoOS;
        public System.Windows.Forms.TextBox tbExecEquipamento;

        private System.Windows.Forms.Label lblExecTecnicosOS;
        public System.Windows.Forms.ComboBox cbExecTecnico;

        private System.Windows.Forms.Label lblExecDiagnosticoOS;
        public System.Windows.Forms.TextBox tbExecDiagnostico;

        private System.Windows.Forms.Label lblExecSolucaoOS;
        public System.Windows.Forms.TextBox tbExecSolucao;

        private System.Windows.Forms.Label lblExecStatusOS;
        public System.Windows.Forms.ComboBox cbExecStatus;

        private System.Windows.Forms.Label lblSubtitulo2;
        private System.Windows.Forms.Label lblExecJustificativaOS;
        public System.Windows.Forms.TextBox tbExecJustificativa;
    }
}
