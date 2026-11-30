using System;
using SIGOS.Ações;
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
    public partial class Equipamentos : Form
    {
        public Equipamentos()
        {
            InitializeComponent();

            // Mostra os equipamentos no grid ao abrir a tela
            QueryEquipamentos q = new QueryEquipamentos();
            q.TodosEquipamentos(this);
        }

        private void lblTitulo2Clique_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bSair_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(new ValidarLogin());
            func.Show();
            this.Close();
        }

        private void bCadastrar_Click_1(object sender, EventArgs e)
        {
            CadastroEquipamentos cad = new CadastroEquipamentos();
            cad.Show();
            this.Close();
        }

        private void bExcluir_Click(object sender, EventArgs e)
        {
            QueryEquipamentos q = new QueryEquipamentos();
            q.ExcluirEquipamento(this);
        }

        private void bPesquisar_Click(object sender, EventArgs e)
        {
            QueryEquipamentos q = new QueryEquipamentos();
            q.PesquisarEquipamentos(this);
        }

        private void bEditar_Click(object sender, EventArgs e)
        {
            // Verifica se alguma linha do grid está selecionada
            if (gvEquipamentos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um equipamento na lista.");
                return;
            }

            int id = Convert.ToInt32(gvEquipamentos.CurrentRow.Cells["idEquipamento"].Value);

            CadastroEquipamentos cad = new CadastroEquipamentos(id);
            cad.Show();
            this.Close();
        }
    }
}