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
    public partial class EditarClientes : Form
    {
        private Clientes cli;

        // construtor
        public EditarClientes(Clientes cli)
        {
            InitializeComponent();
            this.cli = cli;
        }


        private void bSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditarClientes_Load(object sender, EventArgs e)
        {

        }

        private void bEditar_Click(object sender, EventArgs e)
        {
            
            QueryClientes qClientes = new QueryClientes();

            // Verifica se todos os campos estão vazios


            // Caso campo CPF/CNPJ não esteja vazio, executa o comando de atualização de Documento
            if (!tbEditarDoc.Text.Trim().Equals(""))
            {
                qClientes.atualizarDocumento(cli, this);
               
            }

            // Caso campo TELEFONE não esteja vazio, executa o comando de atualização de Telefone
            if (!tbEditarTel.Text.Trim().Equals(""))
            {
                qClientes.atualizarTelefone(cli, this);
                
            }

            // Caso campo NOME não esteja vazio, executa o comando de atualização de Nome
            if (!tbEditarNome.Text.Trim().Equals(""))
            {
                qClientes.atualizarNome(cli, this);
                
            }

            else
            {
                MessageBox.Show("Ao menos um campo precisa ser prenchido!");
                return;
            }

            MessageBox.Show("Cliente atualizado com sucesso!");

            this.Close();
        

        }

       
    }
    }



