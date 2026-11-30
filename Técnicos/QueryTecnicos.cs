using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using SIGOS.Forms;
using System;
using System.Data;
using System.Windows.Forms;

namespace SIGOS.Ações
{
    public class QueryTecnicos
    {
        public QueryTecnicos() { }

        // ========== SELECT / CONSULTA ==========

        public void TodosTecnicos(Tecnicos tec)
        {
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT idTecnico, nome, especialidade, telefone FROM tecnicos WHERE ativo = 1;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                tec.gvTecnicos.DataSource = tabela;

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========== INSERT / CADASTRO ==========

        public void CadastrarTecnico(Tecnicos tec)
        {
            // Verifica se o nome foi preenchido
            if (tec.tbNome.Text == "")
            {
                MessageBox.Show("O nome do técnico deve ser preenchido.");
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "INSERT INTO tecnicos(nome, especialidade, telefone) " +
                             "VALUES (@nome, @especialidade, @telefone);";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@nome", tec.tbNome.Text);
                cmd.Parameters.AddWithValue("@especialidade", tec.tbEspecialidade.Text);
                cmd.Parameters.AddWithValue("@telefone", tec.tbTelefone.Text);

                // se alguma linha foi afetada, então foi cadastrado
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Técnico cadastrado com sucesso!");
                    tec.tbNome.Clear();
                    tec.tbEspecialidade.Clear();
                    tec.tbTelefone.Clear();
                }
                db.conn.Close();

                TodosTecnicos(tec);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========== DELETE / EXCLUIR ==========

        public void ExcluirTecnico(Tecnicos tec)
        {
            if (tec.gvTecnicos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um técnico na lista.");
                return;
            }

            int id = Convert.ToInt32(tec.gvTecnicos.CurrentRow.Cells["idTecnico"].Value);

            DialogResult resposta = MessageBox.Show("Deseja realmente excluir este técnico?",
                                                    "Confirmação", MessageBoxButtons.YesNo);
            if (resposta == DialogResult.No)
            {
                return;
            }

            Conexao db = new Conexao();

            try
            {
                // Impede exclusão se o técnico tiver ordens de serviço
                string sqlVerifica = "SELECT COUNT(*) FROM ordens_servico WHERE idTecnico = @id;";
                MySqlCommand cmdVerifica = new MySqlCommand(sqlVerifica, db.conn);
                cmdVerifica.Parameters.AddWithValue("@id", id);

                if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Este técnico possui ordens de serviço e não pode ser excluído.");
                    db.conn.Close();
                    return;
                }

                string sql = "DELETE FROM tecnicos WHERE idTecnico = @id;";
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@id", id);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Técnico excluído com sucesso!");
                }
                db.conn.Close();

                TodosTecnicos(tec);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
