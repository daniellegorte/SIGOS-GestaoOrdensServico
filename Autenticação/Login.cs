using SIGOS.Ações;
using SIGOS.BancoDados;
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
    public partial class TelaLogin : Form
    {
        public TelaLogin()
        {
            InitializeComponent();
        }

        private void bSair_Click(object sender, EventArgs e)
        {
            // fecha o sistema
            TelaLogin.ActiveForm.Close();
        }

        private void bAcessar_Click(object sender, EventArgs e)
        {
            ValidarLogin validar = new ValidarLogin(tbLogin.Text, tbSenha.Text);
            string resultado;

            // realizar verificações

            // verificar se usuário está vazio
            resultado = validar.VerificaUsuarioVazio();
            if(resultado != "ok")
            {
                MessageBox.Show(resultado);
                return;
            }

            // verificar se senha está vazia
            resultado = validar.VerificarSenhaVazia();
            if (resultado != "ok")
            {
                MessageBox.Show(resultado);
                return;
            }

            // verificar se o login existe
            if (validar.ConsultaUsuBD())
            {
                
                Funcionalidades func = new Funcionalidades(validar);
                MessageBox.Show("Bem vindo ao sistema!");
                func.Show();
                this.Hide();
              
                return;
            }
            else
            {
                MessageBox.Show("Usuário não encontrado!");
                return;
            }
        }

        private void TelaLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
