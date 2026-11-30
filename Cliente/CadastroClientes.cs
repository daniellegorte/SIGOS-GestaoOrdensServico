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
    public partial class CadastroClientes : Form
    {
        private Clientes cli;

        // construtor
        public CadastroClientes(Clientes cli)
        {
            InitializeComponent();
            this.cli = cli;
            
        }

        // sobrecarga
        public CadastroClientes()
        {
            InitializeComponent();
        }
        

        private void bSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CadastroClientes_Load(object sender, EventArgs e)
        {

        }

        private void bCadastrar_Click(object sender, EventArgs e)
        {
           
            QueryClientes qClientes = new QueryClientes();
            qClientes.CadastrarCliente(cli, this);
            this.Close();
        }
    }
}
