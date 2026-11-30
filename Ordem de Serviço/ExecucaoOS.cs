
using SIGOS.Ações;
using System;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    public partial class ExecucaoOS : Form
    {
        public int IdUsuario { get; private set; }

        // Mantém o construtor padrão para compatibilidade com o Designer
        public ExecucaoOS() : this(0)
        {
        }

        public ExecucaoOS(int idUsuario)
        {
            InitializeComponent();

            IdUsuario = idUsuario;

            bBuscar.Click += bBuscar_Click;
            bSalvar.Click += bSalvar_Click;
            bVoltar.Click += bVoltar_Click;

            QueryExecucaoOS q = new QueryExecucaoOS();
            q.PreencherTecnicos(this);
        }

        private void bBuscar_Click(object sender, EventArgs e)
        {
            QueryExecucaoOS q = new QueryExecucaoOS();
            q.BuscarOS(this);
        }

        private void bSalvar_Click(object sender, EventArgs e)
        {
            QueryExecucaoOS q = new QueryExecucaoOS();
            q.SalvarExecucao(this);
        }

        private void bVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ExecucaoOS_Load(object sender, EventArgs e)
        {
        }
    }
}
