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
    }
}
