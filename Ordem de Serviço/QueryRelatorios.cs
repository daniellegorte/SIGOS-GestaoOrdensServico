using MySql.Data.MySqlClient;
using SIGOS.BancoDados;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    // consultas e relatorios do sistema
    public class QueryRelatorios
    {
        public QueryRelatorios() { }

        // pesquisa de ordens de servico com filtros combinados
        public DataTable FiltrarOrdensServico(RelatoriosOS tela)
        {
            Conexao db = new Conexao();
            DataTable tabela = new DataTable();

            try
            {
                string sql = "SELECT os.idOrdem AS 'ID OS', os.abertura AS 'Data Abertura', " +
                             "c.nome AS 'Cliente', t.nome AS 'Tecnico', e.tipo AS 'Equipamento', " +
                             "os.status AS 'Status', os.total AS 'Valor Total' " +
                             "FROM ordens_servico os " +
                             "LEFT JOIN clientes c ON os.idCliente = c.idCliente " +
                             "LEFT JOIN tecnicos t ON os.idTecnico = t.idTecnico " +
                             "LEFT JOIN equipamentos e ON os.idEquipamento = e.idEquipamento " +
                             "WHERE 1=1 ";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = db.conn;

                if (tela.chkFiltrarData.Checked)
                {
                    sql += "AND os.abertura >= @dataInicio AND os.abertura <= @dataFim ";
                    cmd.Parameters.AddWithValue("@dataInicio", tela.dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@dataFim", tela.dtpFim.Value.Date.AddDays(1).AddSeconds(-1));
                }

                if (tela.txtFiltroCliente.Text != "")
                {
                    sql += "AND c.nome LIKE @cliente ";
                    cmd.Parameters.AddWithValue("@cliente", "%" + tela.txtFiltroCliente.Text.Trim() + "%");
                }

                if (tela.txtFiltroTecnico.Text != "")
                {
                    sql += "AND t.nome LIKE @tecnico ";
                    cmd.Parameters.AddWithValue("@tecnico", "%" + tela.txtFiltroTecnico.Text.Trim() + "%");
                }

                if (tela.cbStatus.Text != "TODOS" && tela.cbStatus.Text != "")
                {
                    sql += "AND os.status = @status ";
                    cmd.Parameters.AddWithValue("@status", tela.cbStatus.Text);
                }

                sql += "ORDER BY os.idOrdem DESC;";
                cmd.CommandText = sql;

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

        // relatorio de faturamento: soma das OS nao canceladas
        public DataTable RelatorioFaturamentoPrevisto(RelatoriosOS tela)
        {
            Conexao db = new Conexao();
            DataTable tabela = new DataTable();

            try
            {
                string sql = "SELECT os.idOrdem AS 'ID OS', os.abertura AS 'Data Abertura', " +
                             "c.nome AS 'Cliente', os.status AS 'Status', os.total AS 'Valor Total' " +
                             "FROM ordens_servico os " +
                             "LEFT JOIN clientes c ON os.idCliente = c.idCliente " +
                             "WHERE os.status <> 'CANCELADA' ";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = db.conn;

                if (tela.chkFiltrarDataFat.Checked)
                {
                    sql += "AND os.abertura >= @dataInicio AND os.abertura <= @dataFim ";
                    cmd.Parameters.AddWithValue("@dataInicio", tela.dtpInicioFat.Value.Date);
                    cmd.Parameters.AddWithValue("@dataFim", tela.dtpFimFat.Value.Date.AddDays(1).AddSeconds(-1));
                }

                sql += "ORDER BY os.abertura DESC;";
                cmd.CommandText = sql;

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

        // relatorio de OS pendentes (nao concluidas e nao canceladas)
        public DataTable RelatorioServicosPendentes()
        {
            Conexao db = new Conexao();
            DataTable tabela = new DataTable();

            try
            {
                string sql = "SELECT os.idOrdem AS 'ID OS', os.abertura AS 'Data Abertura', " +
                             "c.nome AS 'Cliente', e.tipo AS 'Equipamento', t.nome AS 'Tecnico', " +
                             "os.status AS 'Status', os.total AS 'Valor Total' " +
                             "FROM ordens_servico os " +
                             "LEFT JOIN clientes c ON os.idCliente = c.idCliente " +
                             "LEFT JOIN equipamentos e ON os.idEquipamento = e.idEquipamento " +
                             "LEFT JOIN tecnicos t ON os.idTecnico = t.idTecnico " +
                             "WHERE os.status NOT IN ('CONCLUIDA', 'CANCELADA') " +
                             "ORDER BY os.abertura ASC;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.Fill(tabela);

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return tabela;
        }

        // relatorio de equipamentos em manutencao
        public DataTable RelatorioEquipamentosManutencao()
        {
            Conexao db = new Conexao();
            DataTable tabela = new DataTable();

            try
            {
                string sql = "SELECT e.idEquipamento AS 'ID Equip.', e.tipo AS 'Equipamento', " +
                             "e.marca AS 'Marca', e.modelo AS 'Modelo', e.numero_serie AS 'Nro Serie', " +
                             "os.idOrdem AS 'ID OS', c.nome AS 'Cliente', t.nome AS 'Tecnico Responsavel', " +
                             "os.abertura AS 'Data Entrada', os.status AS 'Status OS' " +
                             "FROM ordens_servico os " +
                             "INNER JOIN equipamentos e ON os.idEquipamento = e.idEquipamento " +
                             "LEFT JOIN clientes c ON os.idCliente = c.idCliente " +
                             "LEFT JOIN tecnicos t ON os.idTecnico = t.idTecnico " +
                             "WHERE os.status = 'EM ANDAMENTO' " +
                             "ORDER BY os.abertura ASC;";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                adapter.Fill(tabela);

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return tabela;
        }

        // exporta os dados da tabela para CSV
        public void ExportarParaCSV(DataTable tabela, string caminhoArquivo)
        {
            try
            {
                string conteudo = "";

                // linha do cabecalho
                for (int i = 0; i < tabela.Columns.Count; i++)
                {
                    conteudo += tabela.Columns[i].ColumnName;
                    if (i < tabela.Columns.Count - 1)
                        conteudo += ";";
                }
                conteudo += "\r\n";

                // linhas com os registros
                foreach (DataRow linha in tabela.Rows)
                {
                    for (int i = 0; i < tabela.Columns.Count; i++)
                    {
                        string valor = linha[i].ToString();
                        valor = valor.Replace(";", " ");
                        conteudo += valor;
                        if (i < tabela.Columns.Count - 1)
                            conteudo += ";";
                    }
                    conteudo += "\r\n";
                }

                File.WriteAllText(caminhoArquivo, conteudo, Encoding.UTF8);
                MessageBox.Show("Relatório exportado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}