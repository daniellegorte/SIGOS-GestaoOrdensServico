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
    public class QueryClientes
    {
        // Construtor
        public QueryClientes() { }

        

        // ========== SELECT / CONSULTA ==========

        public void TodosClientes(Clientes cli)
        {
            // Conectar com o Banco de Dados
            Conexao db = new Conexao();


            try
            {
                // SELECT = Não tem filtro, todos os resultados serão mostrados
                string sql = "SELECT * FROM clientes;";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();

                adapter.Fill(tabela);
                cli.gvClientes.DataSource = tabela;

                // Caso não tenha resultados
                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum cliente cadastrado no sistema.");
                }

                db.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void ConsultaDocumento(Clientes cli, ConsultaClientes consCliente)
        {
            // Conectar com o Banco de Dados
            Conexao db = new Conexao();

            try
            {
                // Query de pesquisa por documento (CPF ou CNPJ)
                string sql = "SELECT * FROM clientes WHERE documento = '" + consCliente.tbPesquisaDoc.Text + "';";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();

                // Preenche o grid view
                adapter.Fill(tabela);
                cli.gvClientes.DataSource = tabela;


                // Caso nada seja encontrado
                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum cliente encontrado com o respectivo CPF/CNPJ.");

                }

                // Caso nada seja preenchido na pesquisa
                if (consCliente.tbPesquisaDoc.Text == "")
                {
                    MessageBox.Show("Campo CPF/CNPJ precisa ser preenchido.");

                }

                db.conn.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void ConsultaTelefone(Clientes cli, ConsultaClientes consClientes)
        {
            // Conectar com o Banco de Dados
            Conexao db = new Conexao();

            try
            {
                // Query para pesquisa de telefone
                string sql = "SELECT * FROM clientes WHERE telefone = '" + consClientes.tbPesquisaTel.Text + "';";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();

                adapter.Fill(tabela);
                cli.gvClientes.DataSource = tabela;

                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum cliente encontrado com o respectivo telefone.");
                }

                if (consClientes.tbPesquisaTel.Text == "")
                {
                    MessageBox.Show("Campo TELEFONE precisa ser preenchido.");
                }

                db.conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void ConsultaNome(Clientes cli, ConsultaClientes consClientes)
        {
            // Conectar com o Banco de Dados
            Conexao db = new Conexao();

            try
            {
                string sql = "SELECT * FROM clientes WHERE nome LIKE '%" + consClientes.tbPesquisaNome.Text + "%';";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.conn);
                DataTable tabela = new DataTable();

                adapter.Fill(tabela);
                cli.gvClientes.DataSource = tabela;

                if (tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum cliente com o respectivo nome encontrado.");
                }

                if (consClientes.tbPesquisaNome.Text == "")
                {
                    MessageBox.Show("Campo NOME precisa ser preenchido.");
                }

                db.conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========== INSERT / CADASTRO ========== 

        public void CadastrarCliente(Clientes cli, CadastroClientes cadClientes)
        {
            // Verifica se todos os campos foram preenchidos

            if (cadClientes.tbCadastroDoc.Text == "" ||
                cadClientes.tbCadastroNome.Text == "" ||
                cadClientes.tbCadastroTel.Text == ""
                )
            {
                MessageBox.Show("Todos os campos devem ser preenchidos.");
                return;

            }

            // Valida se o campo DOCUMENTOS possui o nº de caracteres correto
            if (cadClientes.tbCadastroDoc.Text.Length < 11 && cadClientes.tbCadastroDoc.Text.Length > 14)
            {
                MessageBox.Show("CPF/CNPJ Inválido!");
                return;

            }

            if (cadClientes.tbCadastroTel.Text.Length < 11)
            {
                MessageBox.Show("Número de telefone inválido!");
                return;

            }

            Conexao db = new Conexao();

            try
            {
                // Lança os dados do cadastro no Banco de Dados
                string sql = "INSERT INTO clientes(documento, nome, telefone) VALUES ('" + cadClientes.tbCadastroDoc.Text + "', '"
                    + cadClientes.tbCadastroNome.Text + "', '" + cadClientes.tbCadastroTel.Text + "');";

                // objeto que permite executar comando SQL
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);

                // executa + verifica se alguma linha foi afetada
                // ou seja: se alguma linha foi alterada, então foi cadastrado
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Cliente cadastrado com sucesso!");
                    TodosClientes(cli);
                    
                }
                db.conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        // ========== UPDATE / ATUALIZAR ========== 
        public void atualizarNome(Clientes cli,EditarClientes edCliente)
        {
            Conexao db = new Conexao();

            try
            {
                // Query de atualização de nome
                string sql = "UPDATE clientes SET nome = '" + edCliente.tbEditarNome.Text + 
                    "' WHERE idCliente = " + edCliente.tbIdCliente.Text + ";";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                
                if (cmd.ExecuteNonQuery() > 0)
                {
                   
                    TodosClientes(cli);
                    
                }

                db.conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        public void atualizarDocumento(Clientes cli, EditarClientes edCliente)
        {
            Conexao db = new Conexao();

            try
            {
                // Query de atualização de documento (CPF/CNPJ)
                string sql = "UPDATE clientes SET documento = '" + edCliente.tbEditarDoc.Text.Trim() + 
                    "' WHERE idCliente = " + edCliente.tbIdCliente.Text + ";";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);

                if (cmd.ExecuteNonQuery() > 0)
                { 
                    TodosClientes(cli);
                }

                db.conn.Close();
            }

            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void atualizarTelefone(Clientes cli, EditarClientes edCliente)
        {
            Conexao db = new Conexao();

            try
            {
                // Query de atualização de telefone
                string sql = "UPDATE clientes SET telefone = '" + edCliente.tbEditarTel.Text.Trim() + 
                    "' WHERE idCliente = " + edCliente.tbIdCliente.Text + ";";
                
                MySqlCommand cmd = new MySqlCommand(sql, db.conn);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    
                    TodosClientes(cli);
                }
                db.conn.Close();
            }

            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========== DELETE / EXCLUIR ========== 

        public void excluirCliente(Clientes cli, ExcluirClientes delCliente)
        {
            Conexao db = new Conexao();

            
            try
            {
                
                //Query para verificar se o cliente possui OS
                string sql = "SELECT * FROM ordens_servico WHERE idCliente = '" +
                    delCliente.tbIdCliente.Text +"';";

                MySqlCommand cmd = new MySqlCommand(sql, db.conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    DialogResult resposta = MessageBox.Show(
                   "Não é possível excluir clientes com Ordens de Serviço.\n Deseja desativar, ao invés disso?",
                   "Atenção",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                    );

                    if (resposta == DialogResult.Yes)
                    {
                        sql = "UPDATE clientes SET ATIVO = 0 WHERE idCliente = '" + delCliente.tbIdCliente.Text + "';";
                        cmd = new MySqlCommand(sql, db.conn);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cliente desativado.");
                        TodosClientes(cli);
                        reader.Close();
                    }

                    else
                    {
                        MessageBox.Show("Operação cancelada.");
                        
                        reader.Close();
                        return;
                    }

                }
                else
                {
                    reader.Close();
                    sql = "DELETE FROM clientes WHERE idCliente = '" + delCliente.tbIdCliente.Text + "';";
                    cmd = new MySqlCommand(sql, db.conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente deletado.");
                    TodosClientes(cli);
                }

                db.conn.Close();
                
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }


}

