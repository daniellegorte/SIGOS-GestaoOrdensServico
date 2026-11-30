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
    public partial class CadastroEquipamentos : Form
    {
        // 0 = cadastrando novo; diferente de 0 = editando esse equipamento
        private int idEdicao = 0;

        public CadastroEquipamentos()
        {
            InitializeComponent();

            // Preenche o combo de clientes ao abrir a tela
            QueryEquipamentos q = new QueryEquipamentos();
            q.PreencherClientes(this);

            // Procura o botão Cadastrar na tela e liga o clique a ele
            Control[] achados = this.Controls.Find("bCadastrar", true);
            if (achados.Length > 0)
            {
                achados[0].Click += CadastrarEquipamento_Click;
            }
        }

        // Usado pelo botão Editar: abre a tela já preenchida
        public CadastroEquipamentos(int id) : this()
        {
            idEdicao = id;
            QueryEquipamentos q = new QueryEquipamentos();
            q.CarregarEquipamento(this, id);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblTitulo2_Click(object sender, EventArgs e)
        {

        }

        private void lblFormatacaoModelo_Click(object sender, EventArgs e)
        {

        }

        private void lblFormatacaoDefeitoInformado_Click(object sender, EventArgs e)
        {

        }

        private void bSair_Click(object sender, EventArgs e)
        {
            Equipamentos equip = new Equipamentos();
            equip.Show();
            this.Close();
        }

        private void CadastroEquipamentos_Load(object sender, EventArgs e)
        {

        }

        private void CadastrarEquipamento_Click(object sender, EventArgs e)
        {
            QueryEquipamentos q = new QueryEquipamentos();

            if (idEdicao == 0)
            {
                q.CadastrarEquipamento(this);
            }
            else
            {
                q.AtualizarEquipamento(this, idEdicao);
            }
        }
    }
}