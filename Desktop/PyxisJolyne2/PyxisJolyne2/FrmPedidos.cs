using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PyxisJolyne2
{
    public partial class FrmPedidos : Form
    {
        private DataTable tabelaPedidos;
        public FrmPedidos()
        {
            InitializeComponent();
        }

        private void FrmPedidos_Load(object sender, EventArgs e)
        {
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.MultiSelect = false;

            dgvPedidos.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                dgvPedidos.ColumnHeadersDefaultCellStyle.BackColor;

            dgvPedidos.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                dgvPedidos.ColumnHeadersDefaultCellStyle.ForeColor;


            ListarPedidos();
        }

        private void ListarPedidos()
        {
            ClsConexao conexao = new ClsConexao();

            DataTable dt = conexao.executarSQL("exec listarPedido");

            tabelaPedidos = dt;
            dgvPedidos.DataSource = dt;

            lblTotal.Text = dt.Rows.Count.ToString();

            lblPendente.Text = dt.AsEnumerable()
                .Count(p => p["Status"].ToString() == "Pendente")
                .ToString();

            lblEntregue.Text = dt.AsEnumerable()
                .Count(p => p["Status"].ToString() == "Concluído")
                .ToString();


            dgvPedidos.ClearSelection();
            dgvPedidos.CurrentCell = null;
        }

        private void txtBusca_Enter(object sender, EventArgs e)
        {
            if(txtBusca.Text == "Busca por número de pedido ou cliente")
            {
                txtBusca.Clear();
                txtBusca.ForeColor = Color.White;
            }
        }

        private void txtBusca_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusca.Text))
            {
                txtBusca.Text = "Busca por número de pedido ou cliente";
                txtBusca.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            if (tabelaPedidos == null)
                return;

            string busca = txtBusca.Text.Trim();

            if (busca == "Busca por id, nome, localização...")
                busca = "";

            if (busca == "")
            {
                dgvPedidos.DataSource = tabelaPedidos;
                return;
            }

            busca = busca.Replace("'", "''");

            DataView filtro = new DataView(tabelaPedidos);

            filtro.RowFilter =
                $"Convert([ID do Pedido], 'System.String') LIKE '%{busca}%' ";

            dgvPedidos.DataSource = filtro;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um pedido!");
                return;
            }

            dgvPedidos.EndEdit();

            DataRowView linha = dgvPedidos.CurrentRow.DataBoundItem as DataRowView;

            if (linha == null)
                return;

            ClsConexao conexao = new ClsConexao();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "atualizarPedido";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idPedido", linha["ID do Pedido"]);
            cmd.Parameters.AddWithValue("@idCliente", linha["ID Cliente"]);
            cmd.Parameters.AddWithValue("@idFuncionario", linha["ID Funcionário"]);
            cmd.Parameters.AddWithValue("@descriPedido", linha["Descrição"]);
            cmd.Parameters.AddWithValue("@dataPedido", Convert.ToDateTime(linha["Data"]));
            cmd.Parameters.AddWithValue("@statusPedido", linha["Status"]);

            DataTable dt = conexao.exSQLParametros(cmd);

            if (dt != null && dt.Rows.Count > 0)
            {
                MessageBox.Show(dt.Rows[0]["Status"].ToString());
                ListarPedidos();
            }
            else
            {
                MessageBox.Show("Não foi possível atualizar o pedido.");
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um pedido!");
                return;
            }

            DataRowView linha = dgvPedidos.CurrentRow.DataBoundItem as DataRowView;

            if (linha == null)
                return;

            int idPedido = Convert.ToInt32(linha["ID do Pedido"]);

            DialogResult resposta = MessageBox.Show(
                "Tem certeza que deseja excluir este pedido?",
                "Excluir pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resposta == DialogResult.Yes)
            {
                ClsConexao conexao = new ClsConexao();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "excluirPedido";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idPedido", idPedido);

                DataTable dt = conexao.exSQLParametros(cmd);

                if (dt != null && dt.Rows.Count > 0)
                {
                    MessageBox.Show(dt.Rows[0]["Status"].ToString());
                    ListarPedidos();
                }
                else
                {
                    MessageBox.Show("Não foi possível excluir o pedido.");
                }
            }
        }
    }
}
