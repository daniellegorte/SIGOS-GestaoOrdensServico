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
    public partial class Funcionalidades : Form
    {

        ValidarLogin validar = new ValidarLogin();
        public Funcionalidades(ValidarLogin validar)
        {
            InitializeComponent();
            this.validar = validar;
        }

        private void Funcionalidades_Load(object sender, EventArgs e)
        {

        }

        private void bClientes_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes(validar.RetornaPerfil());
            clientes.Show();
            this.Hide();

        }

        private void bEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void bOrdemServico_Click(object sender, EventArgs e)
        {
            OrdensServicos os = new OrdensServicos();
            os.ShowDialog();
            this.Hide();
        }

        private void bServicos_Click(object sender, EventArgs e)
        {
            ServicosOS Servicos = new ServicosOS();
            Servicos.ShowDialog();
            this.Close();
        }

        private void bRelatorios_Click(object sender, EventArgs e)
        {
            RelatoriosOS relatorios = new RelatoriosOS();
            relatorios.ShowDialog();
            this.Hide();
        }

        private void bEquipamentos_Click(object sender, EventArgs e)
        {
            Equipamentos equipamentos = new Equipamentos();
            equipamentos.ShowDialog();
            this.Hide();
        }

        private void bTecnicos_Click(object sender, EventArgs e)
        {
            Tecnicos tecnicos = new Tecnicos();
            tecnicos.ShowDialog();
            this.Hide();
        }
    }
}
