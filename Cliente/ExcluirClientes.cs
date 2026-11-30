using SIGOS.Ações;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    public partial class ExcluirClientes : Form
    {

        private Clientes cli;
        
        // construtor
        public ExcluirClientes(Clientes cli)
        {
            InitializeComponent();
            this.cli = cli;
        }


        private void bSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ExcluirClientes_Load(object sender, EventArgs e)
        {

        }

        private void bExcluir_Click(object sender, EventArgs e)
        {
            QueryClientes qClientes = new QueryClientes();
            qClientes.excluirCliente(cli, this);
        }
    }
}
