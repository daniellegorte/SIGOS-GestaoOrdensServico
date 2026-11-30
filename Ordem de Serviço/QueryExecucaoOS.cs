

using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using SIGOS.Forms;
using System;
using System.Data;
using System.Windows.Forms;

namespace SIGOS.Ações
{
    public class QueryExecucaoOS
    {
        public QueryExecucaoOS() { }

        // ========== PREENCHER TÉCNICOS ==========

        public void PreencherTecnicos(ExecucaoOS exec)
        {
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT idTecnico, nome FROM tecnicos WHERE ativo = 1;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                exec.cbExecTecnico.DataSource = tabela;
                exec.cbExecTecnico.DisplayMember = "nome";
                exec.cbExecTecnico.ValueMember = "idTecnico";
                exec.cbExecTecnico.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (db.conn.State == ConnectionState.Open)
                    db.conn.Close();
            }
        }

        // ========== BUSCAR OS ==========

        public void BuscarOS(ExecucaoOS exec)
        {
            if (exec.tbExecNumero.Text.Trim() == "")
            {
                MessageBox.Show("Campo Nº da OS precisa ser preenchido.");
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT o.*, c.nome AS Cliente, e.tipo, e.marca, e.modelo " +
                             "FROM ordens_servico o " +
                             "INNER JOIN clientes c ON o.idCliente = c.idCliente " +
                             "LEFT JOIN equipamentos e ON o.idEquipamento = e.idEquipamento " +
                             "WHERE o.idOrdem = @id;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", exec.tbExecNumero.Text);

                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhuma OS encontrada com esse número.");
                    return;
                }

                DataRow linha = tabela.Rows[0];

                exec.tbExecCliente.Text = linha["Cliente"].ToString();

                exec.tbExecEquipamento.Text =
                    linha["tipo"] + " " +
                    linha["marca"] + " " +
                    linha["modelo"];

                exec.cbExecStatus.Text = linha["status"].ToString();
                exec.tbExecDiagnostico.Text = linha["diagnostico"].ToString();
                exec.tbExecSolucao.Text = linha["solucao"].ToString();
                exec.tbExecJustificativa.Clear();

                if (linha["idTecnico"] == DBNull.Value)
                {
                    exec.cbExecTecnico.SelectedIndex = -1;
                }
                else
                {
                    exec.cbExecTecnico.SelectedValue = linha["idTecnico"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (db.conn.State == ConnectionState.Open)
                    db.conn.Close();
            }
        }

        // ========== SALVAR EXECUÇÃO E HISTÓRICO ==========

        public void SalvarExecucao(ExecucaoOS exec)
        {
            if (exec.tbExecCliente.Text == "")
            {
                MessageBox.Show("Busque uma OS antes de salvar.");
                return;
            }

            if (exec.cbExecStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Escolha o status da OS.");
                return;
            }

            if (exec.IdUsuario <= 0)
            {
                MessageBox.Show("Não foi possível identificar o usuário logado. Entre novamente no sistema.");
                return;
            }

            int idOrdem;

            if (!int.TryParse(exec.tbExecNumero.Text, out idOrdem))
            {
                MessageBox.Show("Número da OS inválido.");
                return;
            }

            string novoStatus = exec.cbExecStatus.Text;

            Conexao db = new Conexao();
            MySqlTransaction transacao = null;

            try
            {
                transacao = db.conn.BeginTransaction();

                // Busca status e valor total da OS
                string sqlAtual =
                    "SELECT status, total FROM ordens_servico WHERE idOrdem = @id;";

                MySqlCommand cmdAtual =
                    new MySqlCommand(sqlAtual, db.conn, transacao);

                cmdAtual.Parameters.AddWithValue("@id", idOrdem);

                string statusAtual = "";
                decimal valorTotal = 0;

                using (MySqlDataReader reader = cmdAtual.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        MessageBox.Show("OS não encontrada.");
                        transacao.Rollback();
                        return;
                    }

                    statusAtual = reader["status"].ToString();

                    if (reader["total"] != DBNull.Value)
                    {
                        valorTotal = Convert.ToDecimal(reader["total"]);
                    }
                }

                // OS encerrada não pode ser alterada
                if (statusAtual == "CONCLUIDA" || statusAtual == "CANCELADA")
                {
                    MessageBox.Show("Essa OS já foi encerrada e não pode ser alterada.");
                    transacao.Rollback();
                    return;
                }

                // Técnico obrigatório para execução
                if (novoStatus != "ABERTA" &&
                    novoStatus != "CANCELADA" &&
                    exec.cbExecTecnico.SelectedIndex == -1)
                {
                    MessageBox.Show("Escolha o técnico responsável pela OS.");
                    transacao.Rollback();
                    return;
                }

                // Validações obrigatórias para conclusão
                if (novoStatus == "CONCLUIDA")
                {
                    if (exec.tbExecDiagnostico.Text.Trim() == "")
                    {
                        MessageBox.Show("Preencha o diagnóstico antes de concluir a OS.");
                        transacao.Rollback();
                        return;
                    }

                    if (exec.tbExecSolucao.Text.Trim() == "")
                    {
                        MessageBox.Show("Registre a solução aplicada antes de concluir a OS.");
                        transacao.Rollback();
                        return;
                    }

                    if (valorTotal <= 0)
                    {
                        MessageBox.Show("Não é possível concluir a OS sem um valor total calculado.");
                        transacao.Rollback();
                        return;
                    }
                }

                // Justificativa obrigatória para cancelamento
                if (novoStatus == "CANCELADA" &&
                    exec.tbExecJustificativa.Text.Trim() == "")
                {
                    MessageBox.Show("Para cancelar a OS, escreva a justificativa.");
                    transacao.Rollback();
                    return;
                }

                // Atualiza a OS e registra a data de início
                // somente na primeira entrada em EM_EXECUCAO
                string sql = "UPDATE ordens_servico SET " +
                             "idTecnico = @tecnico, " +
                             "diagnostico = @diagnostico, " +
                             "solucao = @solucao, " +
                             "inicio_execucao = CASE " +
                             "WHEN @status = 'EM_EXECUCAO' AND inicio_execucao IS NULL " +
                             "THEN NOW() ELSE inicio_execucao END, " +
                             "status = @status, " +
                             "conclusao = @conclusao " +
                             "WHERE idOrdem = @id;";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn, transacao);

                if (exec.cbExecTecnico.SelectedIndex == -1)
                {
                    cmd.Parameters.AddWithValue("@tecnico", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@tecnico", exec.cbExecTecnico.SelectedValue);
                }

                cmd.Parameters.AddWithValue("@diagnostico", exec.tbExecDiagnostico.Text);
                cmd.Parameters.AddWithValue("@solucao", exec.tbExecSolucao.Text);
                cmd.Parameters.AddWithValue("@status", novoStatus);

                if (novoStatus == "CONCLUIDA" || novoStatus == "CANCELADA")
                {
                    cmd.Parameters.AddWithValue("@conclusao", DateTime.Now);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@conclusao", DBNull.Value);
                }

                cmd.Parameters.AddWithValue("@id", idOrdem);

                cmd.ExecuteNonQuery();

                // Registra no histórico somente quando o status muda
                if (statusAtual != novoStatus)
                {
                    string sqlHistorico =
                        "INSERT INTO historico_ordem " +
                        "(idOrdem, idUsuario, status_anterior, status_novo, justificativa) " +
                        "VALUES (@idOrdem, @idUsuario, @anterior, @novo, @justificativa);";

                    MySqlCommand cmdHistorico =
                        new MySqlCommand(sqlHistorico, db.conn, transacao);

                    cmdHistorico.Parameters.AddWithValue("@idOrdem", idOrdem);
                    cmdHistorico.Parameters.AddWithValue("@idUsuario", exec.IdUsuario);
                    cmdHistorico.Parameters.AddWithValue("@anterior", statusAtual);
                    cmdHistorico.Parameters.AddWithValue("@novo", novoStatus);

                    if (novoStatus == "CANCELADA")
                    {
                        cmdHistorico.Parameters.AddWithValue(
                            "@justificativa",
                            exec.tbExecJustificativa.Text.Trim()
                        );
                    }
                    else
                    {
                        cmdHistorico.Parameters.AddWithValue(
                            "@justificativa",
                            DBNull.Value
                        );
                    }

                    cmdHistorico.ExecuteNonQuery();
                }

                // Confirma as operações
                transacao.Commit();

                MessageBox.Show("OS atualizada e histórico registrado com sucesso!");
            }
            catch (Exception ex)
            {
                if (transacao != null)
                {
                    try
                    {
                        transacao.Rollback();
                    }
                    catch
                    {
                    }
                }

                MessageBox.Show("Erro ao salvar a execução: " + ex.Message);
            }
            finally
            {
                if (db.conn.State == ConnectionState.Open)
                    db.conn.Close();
            }
        }
    }
}

