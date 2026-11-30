using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using System;
using System.Data;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    // acesso ao banco para servicos da OS
    public class QueryServicos
    {
        public QueryServicos() { }

        // busca o status da OS no banco
        public string ObterStatusOS(int idOs)
        {
            Conexao db = new Conexao();
            string status = "";

            try
            {
                string sql = "SELECT status FROM ordens_servico WHERE idOrdem = @idOs;";
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@idOs", idOs);

                object resultado = cmd.ExecuteScalar();
                if (resultado != null)
                {
                    status = resultado.ToString().ToUpper();
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return status;
        }

        // lista todos os itens de servico de uma OS
        public DataTable ListarServicosPorOS(int idOs)
        {
            Conexao db = new Conexao();
            DataTable tabela = new DataTable();

            try
            {
                string sql = "SELECT i.idItens AS id_item, s.descricao AS descricao, i.quantidade, i.preco_unitario, " +
                             "(i.quantidade * i.preco_unitario) AS subtotal, 0.00 AS desconto, " +
                             "(i.quantidade * i.preco_unitario) AS total_item " +
                             "FROM itens_ordem i " +
                             "INNER JOIN servicos s ON i.idServico = s.idServico " +
                             "WHERE i.idOrdem = @idOs ORDER BY i.idItens ASC;";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@idOs", idOs);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(tabela);

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return tabela;
        }

        // adiciona um servico e atualiza o total da OS
        public bool AdicionarServico(ServicosOS tela, int idOs, string perfil)
        {
            // verifica se a OS pode ser alterada
            string status = ObterStatusOS(idOs);
            if (status == "CONCLUIDA" || status == "CANCELADA")
            {
                MessageBox.Show("Não é permitido alterar uma OS com status " + status + ".");
                return false;
            }

            if (tela.txtDescricao.Text == "")
            {
                MessageBox.Show("A descrição do serviço deve ser preenchida.");
                return false;
            }

            int quantidade;
            decimal precoUnitario;
            decimal desconto;

            if (!int.TryParse(tela.txtQuantidade.Text, out quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Quantidade inválida. Digite um número inteiro maior que zero.");
                return false;
            }

            if (!decimal.TryParse(tela.txtPrecoUnitario.Text, out precoUnitario) || precoUnitario <= 0)
            {
                MessageBox.Show("Preço unitário inválido.");
                return false;
            }

            if (!decimal.TryParse(tela.txtDesconto.Text, out desconto) || desconto < 0)
            {
                MessageBox.Show("Desconto inválido.");
                return false;
            }

            decimal subtotal = quantidade * precoUnitario;

            if (desconto > subtotal)
            {
                MessageBox.Show("O desconto não pode ser maior que o subtotal do item.");
                return false;
            }

            // desconto acima de 20% so para perfil 0
            if (desconto > subtotal * 0.20m && perfil != "0" && perfil != "ADMIN")
            {
                MessageBox.Show("Desconto acima de 20% só pode ser aplicado pelo Administrador (Perfil 0).");
                return false;
            }

            decimal totalItem = subtotal - desconto;

            Conexao db = new Conexao();

            try
            {
                string sql = "INSERT INTO servicos (descricao, preco, ativo) " +
                             "SELECT @descricao, @preco, 1 WHERE NOT EXISTS (SELECT 1 FROM servicos WHERE descricao = @descricao); " +
                             "INSERT INTO itens_ordem (idOrdem, idServico, quantidade, preco_unitario) " +
                             "VALUES (@idOs, (SELECT idServico FROM servicos WHERE descricao = @descricao LIMIT 1), @quantidade, @preco);";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@idOs", idOs);
                cmd.Parameters.AddWithValue("@descricao", tela.txtDescricao.Text.Trim());
                cmd.Parameters.AddWithValue("@quantidade", quantidade);
                cmd.Parameters.AddWithValue("@preco", precoUnitario);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    db.conn.Close();
                    AtualizarTotalOS(idOs);
                    MessageBox.Show("Serviço adicionado com sucesso!");
                    return true;
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return false;
        }

        // edita um servico existente e atualiza o total da OS
        public bool EditarServico(ServicosOS tela, int idItem, int idOs, string perfil)
        {
            string status = ObterStatusOS(idOs);
            if (status == "CONCLUIDA" || status == "CANCELADA")
            {
                MessageBox.Show("Não é permitido alterar uma OS com status " + status + ".");
                return false;
            }

            if (tela.txtDescricao.Text == "")
            {
                MessageBox.Show("A descrição do serviço deve ser preenchida.");
                return false;
            }

            int quantidade;
            decimal precoUnitario;
            decimal desconto;

            if (!int.TryParse(tela.txtQuantidade.Text, out quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Quantidade inválida. Digite um número inteiro maior que zero.");
                return false;
            }

            if (!decimal.TryParse(tela.txtPrecoUnitario.Text, out precoUnitario) || precoUnitario <= 0)
            {
                MessageBox.Show("Preço unitário inválido.");
                return false;
            }

            if (!decimal.TryParse(tela.txtDesconto.Text, out desconto) || desconto < 0)
            {
                MessageBox.Show("Desconto inválido.");
                return false;
            }

            decimal subtotal = quantidade * precoUnitario;

            if (desconto > subtotal)
            {
                MessageBox.Show("O desconto não pode ser maior que o subtotal do item.");
                return false;
            }

            if (desconto > subtotal * 0.20m && perfil != "0" && perfil != "ADMIN")
            {
                MessageBox.Show("Desconto acima de 20% só pode ser aplicado pelo Administrador (Perfil 0).");
                return false;
            }

            decimal totalItem = subtotal - desconto;

            Conexao db = new Conexao();

            try
            {
                string sql = "INSERT INTO servicos (descricao, preco, ativo) " +
                             "SELECT @descricao, @preco, 1 WHERE NOT EXISTS (SELECT 1 FROM servicos WHERE descricao = @descricao); " +
                             "UPDATE itens_ordem SET idServico = (SELECT idServico FROM servicos WHERE descricao = @descricao LIMIT 1), " +
                             "quantidade = @quantidade, preco_unitario = @preco " +
                             "WHERE idItens = @idItem AND idOrdem = @idOs;";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@descricao", tela.txtDescricao.Text.Trim());
                cmd.Parameters.AddWithValue("@quantidade", quantidade);
                cmd.Parameters.AddWithValue("@preco", precoUnitario);
                cmd.Parameters.AddWithValue("@idItem", idItem);
                cmd.Parameters.AddWithValue("@idOs", idOs);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    db.conn.Close();
                    AtualizarTotalOS(idOs);
                    MessageBox.Show("Serviço atualizado com sucesso!");
                    return true;
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return false;
        }

        // exclui um servico e atualiza o total da OS
        public bool ExcluirServico(int idItem, int idOs)
        {
            string status = ObterStatusOS(idOs);
            if (status == "CONCLUIDA" || status == "CANCELADA")
            {
                MessageBox.Show("Não é permitido alterar uma OS com status " + status + ".");
                return false;
            }

            Conexao db = new Conexao();

            try
            {
                string sql = "DELETE FROM itens_ordem WHERE idItens = @idItem AND idOrdem = @idOs;";
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                cmd.Parameters.AddWithValue("@idItem", idItem);
                cmd.Parameters.AddWithValue("@idOs", idOs);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    db.conn.Close();
                    AtualizarTotalOS(idOs);
                    MessageBox.Show("Serviço excluído com sucesso!");
                    return true;
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return false;
        }

        // soma os itens e grava o valor_total na OS
        public decimal AtualizarTotalOS(int idOs)
        {
            Conexao db = new Conexao();
            decimal totalOS = 0;

            try
            {
                string sqlSoma = "SELECT IFNULL(SUM(quantidade * preco_unitario), 0) FROM itens_ordem WHERE idOrdem = @idOs;";
                MySqlCommand cmdSoma = new MySqlCommand(sqlSoma, db.conn);
                cmdSoma.Parameters.AddWithValue("@idOs", idOs);

                object resultado = cmdSoma.ExecuteScalar();
                if (resultado != null)
                {
                    totalOS = Convert.ToDecimal(resultado);
                }

                string sqlUpdate = "UPDATE ordens_servico SET total = @total WHERE idOrdem = @idOs;";
                MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, db.conn);
                cmdUpdate.Parameters.AddWithValue("@total", totalOS);
                cmdUpdate.Parameters.AddWithValue("@idOs", idOs);
                cmdUpdate.ExecuteNonQuery();

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return totalOS;
        }
    }
}