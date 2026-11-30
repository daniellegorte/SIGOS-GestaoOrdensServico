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
    public partial class Clientes : Form
    {
        private string perfil;
        ValidarLogin validar = new ValidarLogin();
        

        //construtor
        public Clientes(string perfil)
        {
            InitializeComponent();
            this.perfil = perfil;
        }

        // sobrecarga
        public Clientes()
        {
            InitializeComponent();
            validar.RetornaPerfil();
        }
        

        private void bSair_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(validar);
            func.Show();
            this.Close();
        }

        // Assim que a tela de gestão de clientes é aberta,
        // os dados são exibidos no Grid
        private void Clientes_Load(object sender, EventArgs e)
        {
            QueryClientes qClientes = new QueryClientes();
            qClientes.TodosClientes(this);
        }

        private void bPesquisar_Click(object sender, EventArgs e)
        {
            ConsultaClientes consulta = new ConsultaClientes(this);
            consulta.ShowDialog();
            
        }

        private void bCadastrar_Click(object sender, EventArgs e)
        {
            
            
            // Caso o usuário não seja ADMIN, o acesso é negado.
            if (perfil != "ADMIN")
            {
                MessageBox.Show("Perfil não possui autorização para cadastro.");
                return;
            }


            CadastroClientes cadastro = new CadastroClientes(this);
            cadastro.ShowDialog();
            
            
        }

        private void bEditar_Click(object sender, EventArgs e)
        {
            
            
            // Caso o usuário não seja ADMIN, o acesso é negado.
            if (perfil != "ADMIN")
            {
                MessageBox.Show("Perfil não possui autorização para edição.");
                return;
            }
            EditarClientes editar = new EditarClientes(this);
            editar.ShowDialog();
        }

        private void bExcluir_Click(object sender, EventArgs e)
        {
            
            
            // Caso o usuário não seja ADMIN, o acesso é negado.
            if (perfil != "ADMIN")
            {
                MessageBox.Show("Perfil não possui autorização para exclusão.");
                return;
            }
            ExcluirClientes excluir = new ExcluirClientes(this);
            excluir.ShowDialog();
        }
    }
}
