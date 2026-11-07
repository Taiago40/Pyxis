using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
            ListarPedidos();
        }

        private void ListarPedidos()
        {
            ClsConexao conexao = new ClsConexao();

            DataTable dt = conexao.executarSQL("exec listarPedido");

            tabelaPedidos = dt;
            dgvPedidos.DataSource = dt;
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
    }
}
