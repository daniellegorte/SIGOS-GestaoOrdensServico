using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using System;
using System.Windows.Forms;

namespace SIGOS.Ações
{
    public class ValidarLogin
    {
        private string Perfil;
        private int idUsuario;
        private string _username;
        private string _password;
        private Conexao db = null;
        private MySqlDataReader reader = null;

        //construtor
        public ValidarLogin(string username, string password)
        {
            _username = username;
            _password = password;

        }

        public ValidarLogin() { }

        //verificar se o usuário digitado está vazio
        public string VerificaUsuarioVazio()
        {
            string aux = "ok";

            if (string.IsNullOrEmpty(_username))
            {
                aux = "Usuário deve ser preenchido!";
            }

            return aux;
        }

        public string VerificarSenhaVazia()
        {
            string aux = "ok";

            if (string.IsNullOrEmpty(_password))
            {
                aux = "Senha deve ser preenchida!";
            }

            return aux;
        }

        public bool ConsultaUsuBD()
        {
            try
            {
                // abrir banco de dados
                this.db = new Conexao();

                // montar string de pesquisa (query) no banco de dados
                string sql = "SELECT idUsuario, perfil FROM usuarios WHERE LOGIN = '" + _username + "' AND senha = '" + _password + "';";

                // fechar buscas anteriores - caso existentes
                if (this.reader != null) { this.reader.Close(); }

                // buscar mp banco de dados
                // guardar o retorno no data reader
                this.reader = this.db.TransBuscaRegistro(sql);

                // analisando se houve retorno da busca
                // se retornar (false) não tem nenhum registro com esse usuario e senha no banco de dados
                if (this.reader.HasRows)
                {
                    // pega o primeiro registro encontrado
                    this.reader.Read();
                    // pega o "perfil" encontrado e transforma para string (no BD está como ENUM)
                    Perfil = this.reader["perfil"].ToString();
                    // fecha banco de dados e DataReader e retorna (true) usuario e senha existe no banco de dados
                    idUsuario = Convert.ToInt32(this.reader["idUsuario"]);
                    return true;
                }
            }
            catch (Exception ex)
            {

                // caso algum erro de exceção do BD ocorra
                MessageBox.Show(ex.Message);
                if (this.reader != null) { this.reader.Close(); }
                if (this.db.conn != null) { this.db.conn.Close(); }
                return false;
            }
            finally
            {

                // fechar banco de dados e datareader
                this.db.conn.Close();
                this.reader.Close();
            }

            return false;
        }

        // outras classes conseguem acessar o perfil armazenado
        public string RetornaPerfil()
        {
            return Perfil;
        }
        public int RetornaIdUsuario()
        {
            return idUsuario;
        }
    }
}






