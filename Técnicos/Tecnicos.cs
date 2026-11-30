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
    public partial class Tecnicos : Form
    {
        public Tecnicos()
        {
            InitializeComponent();

            // Mostra os técnicos ao abrir a tela
            QueryTecnicos q = new QueryTecnicos();
            q.TodosTecnicos(this);

            // Liga o Excluir e o Voltar pelo texto que aparece neles
            LigarPorTexto(this, "excluir", Excluir_Click);
            LigarPorTexto(this, "voltar", Voltar_Click);
            LigarPorTexto(this, "sair", Voltar_Click);
        }

        // Procura os botões dentro da tela e liga o clique ao método
        private void LigarPorTexto(Control pai, string texto, EventHandler metodo)
        {
            foreach (Control c in pai.Controls)
            {
                if (c is Button && c.Text.ToLower().Contains(texto))
                {
                    c.Click += metodo;
                }
                LigarPorTexto(c, texto, metodo);
            }
        }

        // Este já está ligado ao botão Cadastrar pelo Designer
        private void bCadastrar_Click(object sender, EventArgs e)
        {
            QueryTecnicos q = new QueryTecnicos();
            q.CadastrarTecnico(this);
        }

        private void Tecnicos_Load(object sender, EventArgs e)
        {

        }

        private void Excluir_Click(object sender, EventArgs e)
        {
            QueryTecnicos q = new QueryTecnicos();
            q.ExcluirTecnico(this);
        }

        private void Voltar_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(new ValidarLogin());
            func.Show();
            this.Close();
        }
    }
}