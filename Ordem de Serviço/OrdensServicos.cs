
using SIGOS.Ações;
using System;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    public partial class OrdensServicos : Form
    {
        ValidarLogin validar = new ValidarLogin();

        public OrdensServicos() : this(new ValidarLogin())
        {
        }

        public OrdensServicos(ValidarLogin validar)
        {
            InitializeComponent();

            this.validar = validar;

            tbOSCliente.SelectionChangeCommitted += TrocouCliente;
        }

        private void TrocouCliente(object sender, EventArgs e)
        {
            QueryOrdensServico query = new QueryOrdensServico();
            query.PreencherEquipamentos(this);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void OrdensServicos_Load(object sender, EventArgs e)
        {
            QueryOrdensServico query = new QueryOrdensServico();
            query.PreencherClientes(this);
        }

        private void bVoltar_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(validar);
            func.Show();
            this.Close();
        }

        private void bLimpar_Click(object sender, EventArgs e)
        {
            tbOSNumero.Clear();
            tbOSDescricaodeProblemas.Clear();
            tbOSCliente.SelectedIndex = -1;
            cbOSEquipamentos.SelectedIndex = -1;
            cbOSPrioridade.SelectedIndex = -1;
            cbOSStatus.SelectedIndex = -1;
        }

        private void tbOSNumero_TextChanged(object sender, EventArgs e)
        {
        }

        private void bSalvar_Click(object sender, EventArgs e)
        {
            QueryOrdensServico query = new QueryOrdensServico();
            query.CadastrarOrdem(this);
        }

        private void tbOSCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void bExecutarOS_Click(object sender, EventArgs e)
        {
            ExecucaoOS tela = new ExecucaoOS(validar.RetornaIdUsuario());
            tela.ShowDialog();
        }
    }
}
