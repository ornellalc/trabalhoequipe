using equipe.objeto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace equipe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncadastrar_Click(object sender, EventArgs e)
        {
      
                // validação simples antes de enviar ao banco
                if (string.IsNullOrWhiteSpace(txtproduto.Text))
                {
                    MessageBox.Show("Informe o produto.");
                    txtproduto.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtnome.Text))
                {
                    MessageBox.Show("Informe o nome.");
                    txtnome.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(cmbstatus.Text))
                {
                    MessageBox.Show("Selecione o status.");
                    cmbstatus.DroppedDown = true;
                    return;
                }

                conexao con = new conexao();

                var fin = new financeiro
                {
                    produto = txtproduto.Text.Trim(),          
                    data = dateTimePicker1.Value.Date,
                    status = cmbstatus.Text,
                    nome = txtnome.Text.Trim()
                };

                if (fin.cadastrar(con))
                {
                    MessageBox.Show("Cadastrado com sucesso!");
                    // opcional: recarregar grid
                    // dataGridView1.DataSource = con.obterdados("SELECT * FROM financeiro");
                }

            }

        private void btnexcluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) //pedimos ajuda do pgt aqui pq nao tava rodando e vc nao podia ajudar!
            {
                MessageBox.Show("Selecione um registro válido para excluir.");
                return;
            }

            conexao conexao = new conexao();
            financeiro financeiro = new financeiro();
            financeiro.id = id;

            if (financeiro.excluir(conexao))
            {
                MessageBox.Show("Excluído com sucesso!!");

                // Recarregar os dados no grid em vez de apenas Refresh()
                dataGridView1.DataSource = conexao.obterdados("SELECT * FROM financeiro");
            }
        }

        private void btnpesquisar_Click(object sender, EventArgs e)
        {
            conexao com = new conexao();
            com.getConexao();

            if (string.IsNullOrEmpty(txtpesquisar.Text))
            {
                // Sem filtro → lista tudo
                dataGridView1.DataSource = com.obterdados("SELECT * FROM financeiro");
            }
            else
            {
                // Pesquisa por produto ou nome do responsável
                string sql = "SELECT * FROM financeiro " +
                             "WHERE produto LIKE '%" + txtpesquisar.Text + "%' " +
                             "OR nome LIKE '%" + txtpesquisar.Text + "%'";

                dataGridView1.DataSource = com.obterdados(sql);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
   

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells["id"].Value.ToString();
                txtproduto.Text = row.Cells["produto"].Value.ToString();
                txtnome.Text = row.Cells["nome"].Value.ToString();
                cmbstatus.Text = row.Cells["status"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["data"].Value);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conexao com = new conexao();
            com.getConexao();

            // Carrega os dados na tabela
            dataGridView1.DataSource = com.obterdados("SELECT * FROM financeiro");
            cmbstatus.Items.Add("perdido");
            cmbstatus.Items.Add("encontrado");
        }
    }
}
