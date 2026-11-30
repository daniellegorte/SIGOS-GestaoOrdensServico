using SIGOS.Ações;
using System;
using System.Data;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    public partial class RelatoriosOS : Form
    {
        QueryRelatorios qRelatorios = new QueryRelatorios();
        ValidarLogin validar = new ValidarLogin();
        private string perfil;

        //construtor
        public RelatoriosOS(string perfil)
        {
            InitializeComponent();
            this.perfil = perfil;
        }

        //sobrecarga
        public RelatoriosOS() {
            InitializeComponent();    
        }

        private void RelatoriosOS_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            dtpInicio.Value = DateTime.Today.AddDays(-30);
            dtpFim.Value = DateTime.Today;
            dtpInicioFat.Value = DateTime.Today.AddDays(-30);
            dtpFimFat.Value = DateTime.Today;

            CarregarPesquisaOS();
            CarregarRelatorioFaturamento();
            CarregarRelatorioPendentes();
            CarregarRelatorioEquipamentos();
        }

        private void chkFiltrarData_CheckedChanged(object sender, EventArgs e)
        {
            dtpInicio.Enabled = chkFiltrarData.Checked;
            dtpFim.Enabled = chkFiltrarData.Checked;
        }

        private void chkFiltrarDataFat_CheckedChanged(object sender, EventArgs e)
        {
            dtpInicioFat.Enabled = chkFiltrarDataFat.Checked;
            dtpFimFat.Enabled = chkFiltrarDataFat.Checked;
        }

        // pesquisa de OS com filtros
        private void CarregarPesquisaOS()
        {
            DataTable tabela = qRelatorios.FiltrarOrdensServico(this);
            dgvPesquisaOS.DataSource = tabela;

            if (dgvPesquisaOS.Columns.Contains("Valor Total"))
            {
                dgvPesquisaOS.Columns["Valor Total"].DefaultCellStyle.Format = "N2";
            }

            lblTotalPesquisa.Text = "Total de Registros: " + tabela.Rows.Count;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarPesquisaOS();
        }

        private void btnLimparFiltros_Click(object sender, EventArgs e)
        {
            chkFiltrarData.Checked = false;
            txtFiltroCliente.Clear();
            txtFiltroTecnico.Clear();
            cbStatus.SelectedIndex = 0;
            CarregarPesquisaOS();
        }

        // relatorio de faturamento previsto
        private void CarregarRelatorioFaturamento()
        {
            DataTable tabela = qRelatorios.RelatorioFaturamentoPrevisto(this);
            dgvFaturamento.DataSource = tabela;

            if (dgvFaturamento.Columns.Contains("Valor Total"))
            {
                dgvFaturamento.Columns["Valor Total"].DefaultCellStyle.Format = "N2";
            }

            decimal total = 0;
            for (int i = 0; i < tabela.Rows.Count; i++)
            {
                if (tabela.Rows[i]["Valor Total"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(tabela.Rows[i]["Valor Total"]);
                }
            }

            lblTotalFaturamento.Text = "Total Previsto: R$ " + total.ToString("N2") + " (" + tabela.Rows.Count + " OS)";
        }

        private void btnGerarFaturamento_Click(object sender, EventArgs e)
        {
            CarregarRelatorioFaturamento();
        }

        // relatorio de servicos pendentes
        private void CarregarRelatorioPendentes()
        {
            DataTable tabela = qRelatorios.RelatorioServicosPendentes();
            dgvPendentes.DataSource = tabela;

            if (dgvPendentes.Columns.Contains("Valor Total"))
            {
                dgvPendentes.Columns["Valor Total"].DefaultCellStyle.Format = "N2";
            }

            decimal total = 0;
            for (int i = 0; i < tabela.Rows.Count; i++)
            {
                if (tabela.Rows[i]["Valor Total"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(tabela.Rows[i]["Valor Total"]);
                }
            }

            lblTotalPendentes.Text = "OS Pendentes: " + tabela.Rows.Count + " | Total: R$ " + total.ToString("N2");
        }

        private void btnAtualizarPendentes_Click(object sender, EventArgs e)
        {
            CarregarRelatorioPendentes();
        }

        // relatorio de equipamentos em manutencao
        private void CarregarRelatorioEquipamentos()
        {
            DataTable tabela = qRelatorios.RelatorioEquipamentosManutencao();
            dgvEquipamentos.DataSource = tabela;

            lblTotalEquipamentos.Text = "Equipamentos em Manutenção: " + tabela.Rows.Count;
        }

        private void btnAtualizarEquipamentos_Click(object sender, EventArgs e)
        {
            CarregarRelatorioEquipamentos();
        }

        // metodo simples para exportar qualquer uma das grids
        private void ExportarGrid(DataGridView dgv, string nomeArquivo)
        {
            if (dgv.DataSource == null)
            {
                MessageBox.Show("Não há dados para exportar.");
                return;
            }

            DataTable tabela = (DataTable)dgv.DataSource;
            if (tabela.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum registro encontrado para exportar.");
                return;
            }

            SaveFileDialog salvar = new SaveFileDialog();
            salvar.Filter = "Arquivo CSV (*.csv)|*.csv";
            salvar.FileName = nomeArquivo + ".csv";

            if (salvar.ShowDialog() == DialogResult.OK)
            {
                qRelatorios.ExportarParaCSV(tabela, salvar.FileName);
            }
        }

        private void btnExportarPesquisa_Click(object sender, EventArgs e)
        {
            ExportarGrid(dgvPesquisaOS, "pesquisa_os");
        }

        private void btnExportarFaturamento_Click(object sender, EventArgs e)
        {
            ExportarGrid(dgvFaturamento, "faturamento_previsto");
        }

        private void btnExportarPendentes_Click(object sender, EventArgs e)
        {
            ExportarGrid(dgvPendentes, "servicos_pendentes");
        }

        private void btnExportarEquipamentos_Click(object sender, EventArgs e)
        {
            ExportarGrid(dgvEquipamentos, "equipamentos_manutencao");
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(validar);
            func.Show();
            this.Close();
        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
