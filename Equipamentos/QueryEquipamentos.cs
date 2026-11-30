using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using SIGOS.Forms;
using System;
using System.Data;
using System.Windows.Forms;

namespace SIGOS.Ações
{
    public class QueryEquipamentos
    {
        public QueryEquipamentos() { }

        // ========== SELECT / CONSULTA ==========

        // Mostra todos os equipamentos no grid, junto com o nome do cliente
        public void TodosEquipamentos(Equipamentos equip)
        {
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT e.idEquipamento, c.nome AS Cliente, e.tipo, e.marca, e.modelo, e.numero_serie, e.defeito " +
                             "FROM equipamentos e INNER JOIN clientes c ON e.idCliente = c.idCliente;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                equip.gvEquipamentos.DataSource = tabela;

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Preenche o combo de clientes da tela de cadastro
        public void PreencherClientes(CadastroEquipamentos cad)
        {
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT idCliente, nome FROM clientes WHERE ativo = 1;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                cad.cbCadastroCliente.DataSource = tabela;
                cad.cbCadastroCliente.DisplayMember = "nome";
                cad.cbCadastroCliente.ValueMember = "idCliente";

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========== INSERT / CADASTRO ==========

        public void CadastrarEquipamento(CadastroEquipamentos cad)
        {
            // Verifica se os campos obrigatórios foram preenchidos
            if (cad.tbCadastroTipo.Text == "" ||
                cad.cbCadastroCliente.SelectedValue == null)
            {
                MessageBox.Show("Tipo e cliente devem ser preenchidos.");
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "INSERT INTO equipamentos(idCliente, tipo, marca, modelo, numero_serie, defeito) " +
                             "VALUES (@cliente, @tipo, @marca, @modelo, @serie, @defeito);";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@cliente", cad.cbCadastroCliente.SelectedValue);
                cmd.Parameters.AddWithValue("@tipo", cad.tbCadastroTipo.Text);
                cmd.Parameters.AddWithValue("@marca", cad.tbCadastroMarca.Text);
                cmd.Parameters.AddWithValue("@modelo", cad.tbCadastroModelo.Text);
                cmd.Parameters.AddWithValue("@serie", cad.tbCadastroNumDeSerie.Text);
                cmd.Parameters.AddWithValue("@defeito", cad.tbCadastroDefeitoInformado.Text);

                // se alguma linha foi afetada, então foi cadastrado
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Equipamento cadastrado com sucesso!");
                }
                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // ========== DELETE / EXCLUIR ==========

        public void ExcluirEquipamento(Equipamentos equip)
        {
            // Verifica se alguma linha do grid está selecionada
            if (equip.gvEquipamentos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um equipamento na lista.");
                return;
            }

            int id = Convert.ToInt32(equip.gvEquipamentos.CurrentRow.Cells["idEquipamento"].Value);

            // Pede confirmação antes de excluir
            DialogResult resposta = MessageBox.Show("Deseja realmente excluir este equipamento?",
                                                    "Confirmação", MessageBoxButtons.YesNo);
            if (resposta == DialogResult.No)
            {
                return;
            }

            Conexao db = new Conexao();

            try
            {
                // Impede exclusão se o equipamento tiver ordens de serviço
                string sqlVerifica = "SELECT COUNT(*) FROM ordens_servico WHERE idEquipamento = @id;";
                MySqlCommand cmdVerifica = new MySqlCommand(sqlVerifica, db.conn);
                cmdVerifica.Parameters.AddWithValue("@id", id);

                if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Este equipamento possui ordens de serviço e não pode ser excluído.");
                    db.conn.Close();
                    return;
                }

                string sql = "DELETE FROM equipamentos WHERE idEquipamento = @id;";
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@id", id);

                // se alguma linha foi afetada, então foi excluído
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Equipamento excluído com sucesso!");
                    TodosEquipamentos(equip);
                }
                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // Pesquisa por cliente, tipo, marca, modelo ou número de série
        public void PesquisarEquipamentos(Equipamentos equip)
        {
            // Se o campo estiver vazio, mostra todos
            if (equip.tbPesquisa.Text == "")
            {
                TodosEquipamentos(equip);
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT e.idEquipamento, c.nome AS Cliente, e.tipo, e.marca, e.modelo, e.numero_serie, e.defeito " +
                             "FROM equipamentos e INNER JOIN clientes c ON e.idCliente = c.idCliente " +
                             "WHERE c.nome LIKE @busca OR e.tipo LIKE @busca OR e.marca LIKE @busca " +
                             "OR e.modelo LIKE @busca OR e.numero_serie LIKE @busca;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.SelectCommand.Parameters.AddWithValue("@busca", "%" + equip.tbPesquisa.Text + "%");

                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                equip.gvEquipamentos.DataSource = tabela;

                // Caso nada seja encontrado
                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum equipamento encontrado.");
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // ========== UPDATE / EDITAR ==========

        // Carrega os dados do equipamento nos campos da tela de cadastro
        public void CarregarEquipamento(CadastroEquipamentos cad, int id)
        {
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT idCliente, tipo, marca, modelo, numero_serie, defeito " +
                             "FROM equipamentos WHERE idEquipamento = @id;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);

                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                if (tabela.Rows.Count > 0)
                {
                    DataRow linha = tabela.Rows[0];
                    cad.cbCadastroCliente.SelectedValue = linha["idCliente"];
                    cad.tbCadastroTipo.Text = linha["tipo"].ToString();
                    cad.tbCadastroMarca.Text = linha["marca"].ToString();
                    cad.tbCadastroModelo.Text = linha["modelo"].ToString();
                    cad.tbCadastroNumDeSerie.Text = linha["numero_serie"].ToString();
                    cad.tbCadastroDefeitoInformado.Text = linha["defeito"].ToString();
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void AtualizarEquipamento(CadastroEquipamentos cad, int id)
        {
            // Verifica se os campos obrigatórios foram preenchidos
            if (cad.tbCadastroTipo.Text == "" ||
                cad.cbCadastroCliente.SelectedValue == null)
            {
                MessageBox.Show("Tipo e cliente devem ser preenchidos.");
                return;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "UPDATE equipamentos SET idCliente = @cliente, tipo = @tipo, marca = @marca, " +
                             "modelo = @modelo, numero_serie = @serie, defeito = @defeito " +
                             "WHERE idEquipamento = @id;";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@cliente", cad.cbCadastroCliente.SelectedValue);
                cmd.Parameters.AddWithValue("@tipo", cad.tbCadastroTipo.Text);
                cmd.Parameters.AddWithValue("@marca", cad.tbCadastroMarca.Text);
                cmd.Parameters.AddWithValue("@modelo", cad.tbCadastroModelo.Text);
                cmd.Parameters.AddWithValue("@serie", cad.tbCadastroNumDeSerie.Text);
                cmd.Parameters.AddWithValue("@defeito", cad.tbCadastroDefeitoInformado.Text);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Equipamento atualizado com sucesso!");

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}