using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using SIGOS.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace SIGOS.Ações
{
    // comunicar com o banco de dados
    public class QueryOrdensServico
    {
        // Construtor
        public QueryOrdensServico() { }

        // ========== SELECT / CONSULTA ==========

        public void PreencherClientes(OrdensServicos os)
        {
            // Conectar com o Banco de Dados
            Conexao db = new Conexao();

            try
            {
                // Busca só os clientes ativos
                string sql = "SELECT idCliente, nome FROM clientes WHERE ativo = 1;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();

                adapter.Fill(tabela);

                // Preenche o combo: mostra o nome e guarda o id
                os.tbOSCliente.DataSource = tabela;
                os.tbOSCliente.DisplayMember = "nome";
                os.tbOSCliente.ValueMember = "idCliente";

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // Preenche o combo de equipamentos só com os do cliente escolhido
        public void PreencherEquipamentos(OrdensServicos os)
        {
            // Se nenhum cliente estiver selecionado, limpa o combo
            if (os.tbOSCliente.SelectedValue == null)
            {
                os.cbOSEquipamentos.DataSource = null;
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT idEquipamento, CONCAT(tipo, ' - ', IFNULL(modelo, '')) AS descricao " +
                             "FROM equipamentos WHERE idCliente = @cliente;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.SelectCommand.Parameters.AddWithValue("@cliente", os.tbOSCliente.SelectedValue);

                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                os.cbOSEquipamentos.DataSource = tabela;
                os.cbOSEquipamentos.DisplayMember = "descricao";
                os.cbOSEquipamentos.ValueMember = "idEquipamento";

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // ========== INSERT / CADASTRO ==========

        // ========== INSERT / CADASTRO ==========

        public void CadastrarOrdem(OrdensServicos os)
        {
            // Verifica se os campos obrigatórios foram preenchidos
            if (os.tbOSCliente.SelectedValue == null ||
                os.cbOSEquipamentos.SelectedValue == null ||
                os.cbOSPrioridade.Text == "")
            {
                MessageBox.Show("Cliente, equipamento e prioridade devem ser preenchidos.");
                return;
            }

            // O banco só aceita MEDIA (sem acento) e tudo em maiúsculo
            string prioridade = os.cbOSPrioridade.Text.Replace("É", "E").ToUpper();

            Conexao db = new Conexao();
            MySqlTransaction transacao = null;

            try
            {
                // Começa a transação: só vale se as duas operações derem certo
                transacao = db.conn.BeginTransaction();

                // 1) Cria a OS (toda OS nova começa como ABERTA)
                string sql = "INSERT INTO ordens_servico(idCliente, idEquipamento, abertura, prioridade, status) " +
                             "VALUES (@cliente, @equip, @abertura, @prioridade, 'ABERTA');";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn, transacao);
                cmd.Parameters.AddWithValue("@cliente", os.tbOSCliente.SelectedValue);
                cmd.Parameters.AddWithValue("@equip", os.cbOSEquipamentos.SelectedValue);
                cmd.Parameters.AddWithValue("@abertura", os.dtpOSDatadeAbertura.Value);
                cmd.Parameters.AddWithValue("@prioridade", prioridade);
                cmd.ExecuteNonQuery();

                long numeroOS = cmd.LastInsertedId;

                // 2) Guarda a descrição do problema no defeito do equipamento
                if (os.tbOSDescricaodeProblemas.Text != "")
                {
                    string sqlDefeito = "UPDATE equipamentos SET defeito = @defeito WHERE idEquipamento = @equip;";

                    MySqlCommand cmdDefeito = new MySqlCommand(sqlDefeito, db.conn, transacao);
                    cmdDefeito.Parameters.AddWithValue("@defeito", os.tbOSDescricaodeProblemas.Text);
                    cmdDefeito.Parameters.AddWithValue("@equip", os.cbOSEquipamentos.SelectedValue);
                    cmdDefeito.ExecuteNonQuery();
                }

                // Deu tudo certo: confirma as duas operações
                transacao.Commit();

                os.tbOSNumero.Text = numeroOS.ToString();
                MessageBox.Show("Ordem de serviço aberta com sucesso!");

                db.conn.Close();
            }
            catch (Exception ex)
            {
                // Deu erro: desfaz tudo
                if (transacao != null)
                {
                    transacao.Rollback();
                }
                MessageBox.Show(ex.Message);
            }
        }
    }
}
