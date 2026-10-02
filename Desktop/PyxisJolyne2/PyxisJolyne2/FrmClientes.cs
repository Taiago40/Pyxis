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
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ListarClientes();

        }

        private void ListarClientes()
        {
            ClsConexao banco = new ClsConexao();

            DataTable dt = banco.executarSQL("exec listarClientes");
            dgvClientes.DataSource = dt;
        }

        private void txtBusca_Enter(object sender, EventArgs e)
        {
            txtBusca.Text = "";
            txtBusca.ForeColor = Color.White;
        }

        private void txtBusca_Leave(object sender, EventArgs e)
        {
            txtBusca.Text = "Buscar cliente...";
            txtBusca.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
