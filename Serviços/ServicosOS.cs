using SIGOS.Ações;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SIGOS.Forms
{
    public partial class ServicosOS : Form
    {

        ValidarLogin validar = new ValidarLogin();
        QueryServicos qServicos = new QueryServicos();
        private string perfil;
        private int idOsAtual = 0;

        //construtor
        public ServicosOS(string perfil)
        {
            InitializeComponent();
            this.perfil = perfil;
        }

        //sobrecarga
        public ServicosOS() {
            InitializeComponent();
        }

        private void ServicosOS_Load(object sender, EventArgs e)
        {
            // perfil 1 nao pode alterar nada
            if (perfil == "1")
            {
                btnAdicionar.Enabled = false;
                btnEditar.Enabled = false;
                btnExcluir.Enabled = false;
            }
        }

        // carrega o status e os itens da OS informada
        private void btnCarregarOS_Click(object sender, EventArgs e)
        {
            if (txtIdOS.Text == "")
            {
                MessageBox.Show("Informe o número da Ordem de Serviço.");
                return;
            }

            int idOs;
            if (!int.TryParse(txtIdOS.Text, out idOs) || idOs <= 0)
            {
                MessageBox.Show("Número de OS inválido.");
                return;
            }

            string status = qServicos.ObterStatusOS(idOs);

            if (status == "")
            {
                MessageBox.Show("Ordem de Serviço número " + idOs + " não encontrada.");
                lblStatusOS.Text = "Não encontrada";
                lblStatusOS.ForeColor = Color.Red;
                dgvServicos.DataSource = null;
                lblTotalOS.Text = "R$ 0,00";
                return;
            }

            idOsAtual = idOs;
            lblStatusOS.Text = status;

            if (status == "CONCLUIDA" || status == "CANCELADA")
            {
                lblStatusOS.ForeColor = Color.DarkRed;
                btnAdicionar.Enabled = false;
                btnEditar.Enabled = false;
                btnExcluir.Enabled = false;
                MessageBox.Show("Esta OS está com status " + status + ". Alterações estão bloqueadas.");
            }
            else
            {
                lblStatusOS.ForeColor = Color.DarkGreen;
                if (perfil != "1")
                {
                    btnAdicionar.Enabled = true;
                    btnEditar.Enabled = true;
                    btnExcluir.Enabled = true;
                }
            }

            CarregarServicos();
        }

        // preenche o DataGridView com os servicos da OS atual
        private void CarregarServicos()
        {
            DataTable tabela = qServicos.ListarServicosPorOS(idOsAtual);
            dgvServicos.DataSource = tabela;

            if (dgvServicos.Columns.Contains("id_item"))
                dgvServicos.Columns["id_item"].HeaderText = "Item";
            if (dgvServicos.Columns.Contains("descricao"))
                dgvServicos.Columns["descricao"].HeaderText = "Descrição";
            if (dgvServicos.Columns.Contains("quantidade"))
                dgvServicos.Columns["quantidade"].HeaderText = "Qtd";
            if (dgvServicos.Columns.Contains("preco_unitario"))
            {
                dgvServicos.Columns["preco_unitario"].HeaderText = "Preço Unit. (R$)";
                dgvServicos.Columns["preco_unitario"].DefaultCellStyle.Format = "N2";
            }
            if (dgvServicos.Columns.Contains("subtotal"))
            {
                dgvServicos.Columns["subtotal"].HeaderText = "Subtotal (R$)";
                dgvServicos.Columns["subtotal"].DefaultCellStyle.Format = "N2";
            }
            if (dgvServicos.Columns.Contains("desconto"))
            {
                dgvServicos.Columns["desconto"].HeaderText = "Desconto (R$)";
                dgvServicos.Columns["desconto"].DefaultCellStyle.Format = "N2";
            }
            if (dgvServicos.Columns.Contains("total_item"))
            {
                dgvServicos.Columns["total_item"].HeaderText = "Total (R$)";
                dgvServicos.Columns["total_item"].DefaultCellStyle.Format = "N2";
            }

            decimal totalOS = qServicos.AtualizarTotalOS(idOsAtual);
            lblTotalOS.Text = "R$ " + totalOS.ToString("N2");
        }

        // calcula subtotal e total do item enquanto o usuario digita
        private void txtCalculo_TextChanged(object sender, EventArgs e)
        {
            int quantidade = 0;
            decimal preco = 0;
            decimal desconto = 0;

            int.TryParse(txtQuantidade.Text, out quantidade);
            decimal.TryParse(txtPrecoUnitario.Text, out preco);
            decimal.TryParse(txtDesconto.Text, out desconto);

            if (quantidade > 0 && preco > 0)
            {
                decimal subtotal = quantidade * preco;
                txtSubtotal.Text = subtotal.ToString("N2");
                txtTotalItem.Text = (subtotal - desconto).ToString("N2");
            }
            else
            {
                txtSubtotal.Text = "0,00";
                txtTotalItem.Text = "0,00";
            }
        }

        private void txtIdOS_KeyPress(object sender, KeyPressEventArgs e)
        {
            // so aceita numeros
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (perfil == "1")
            {
                MessageBox.Show("Perfil não possui autorização para adicionar serviços.");
                return;
            }

            if (idOsAtual <= 0)
            {
                MessageBox.Show("Carregue uma Ordem de Serviço antes de adicionar o serviço.");
                return;
            }

            if (qServicos.AdicionarServico(this, idOsAtual, perfil))
            {
                CarregarServicos();
                LimparCampos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (perfil == "1")
            {
                MessageBox.Show("Perfil não possui autorização para editar serviços.");
                return;
            }

            if (txtIdItem.Text == "")
            {
                MessageBox.Show("Selecione um item na tabela para editar.");
                return;
            }

            int idItem = int.Parse(txtIdItem.Text);
            if (qServicos.EditarServico(this, idItem, idOsAtual, perfil))
            {
                CarregarServicos();
                LimparCampos();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (perfil == "1")
            {
                MessageBox.Show("Perfil não possui autorização para excluir serviços.");
                return;
            }

            if (txtIdItem.Text == "")
            {
                MessageBox.Show("Selecione um item na tabela para excluir.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir o serviço selecionado?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                int idItem = int.Parse(txtIdItem.Text);
                if (qServicos.ExcluirServico(idItem, idOsAtual))
                {
                    CarregarServicos();
                    LimparCampos();
                }
            }
        }

        // ao clicar em uma linha, preenche os campos para edicao
        private void dgvServicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvServicos.Rows[e.RowIndex].Cells["id_item"].Value != null)
            {
                DataGridViewRow linha = dgvServicos.Rows[e.RowIndex];

                txtIdItem.Text = linha.Cells["id_item"].Value.ToString();
                txtDescricao.Text = linha.Cells["descricao"].Value.ToString();
                txtQuantidade.Text = linha.Cells["quantidade"].Value.ToString();
                txtPrecoUnitario.Text = Convert.ToDecimal(linha.Cells["preco_unitario"].Value).ToString("N2");
                txtSubtotal.Text = Convert.ToDecimal(linha.Cells["subtotal"].Value).ToString("N2");
                txtDesconto.Text = Convert.ToDecimal(linha.Cells["desconto"].Value).ToString("N2");
                txtTotalItem.Text = Convert.ToDecimal(linha.Cells["total_item"].Value).ToString("N2");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtIdItem.Clear();
            txtDescricao.Clear();
            txtQuantidade.Text = "1";
            txtPrecoUnitario.Text = "0,00";
            txtSubtotal.Text = "0,00";
            txtDesconto.Text = "0,00";
            txtTotalItem.Text = "0,00";
            txtDescricao.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Funcionalidades func = new Funcionalidades(validar);
            func.Show();
            this.Close();
        }
    }
}
