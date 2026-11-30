using SIGOS.Ações;
using System;
using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using SIGOS.Forms;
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
    
    public partial class ConsultaClientes : Form
    {
        
        private Clientes cli;
        

        // construtor
        public ConsultaClientes(Clientes cli)
        {
            InitializeComponent();
            this.cli = cli;
        }

        // sobrecarga
        public ConsultaClientes()
        {
            InitializeComponent();
        }

        private void bSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bPesquisaTodos_Click(object sender, EventArgs e)
        {
            
            QueryClientes qClientes = new QueryClientes();
            qClientes.TodosClientes(cli);
            this.Close();
            cli.Show();
            
        }

        private void bPesquisar_Click(object sender, EventArgs e)
        {
            
            QueryClientes qClientes = new QueryClientes();

            // Verifica se todos os campos estão vazios
         

            // Caso campo CPF/CNPJ não esteja vazio, executa o comando de consulta de Documento
            if (!tbPesquisaDoc.Text.Trim().Equals(""))
            {
                qClientes.ConsultaDocumento(cli, this);
            }

            // Caso campo TELEFONE não esteja vazio, executa o comando de consulta de Telefone
            else if (!tbPesquisaTel.Text.Trim().Equals(""))
            {
                qClientes.ConsultaTelefone(cli, this);
            }

            // Caso campo NOME não esteja vazio, executa o comando de consulta de Nome
            else if (!tbPesquisaNome.Text.Trim().Equals(""))
            {
                qClientes.ConsultaNome(cli, this);
            }
            else
            {
                MessageBox.Show("Ao menos um campo precisa ser prenchido!");
                return;
            }

            this.Close();
        }

        private void ConsultaClientes_Load(object sender, EventArgs e)
        {

        }

       
    }
}
