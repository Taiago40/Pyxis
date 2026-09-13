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
    public partial class FrmFuncionarios : Form
    {
        public FrmFuncionarios()
        {
            InitializeComponent();
        }

        private void FrmFuncionarios_Load(object sender, EventArgs e)
        {
            ListarFuncionario();

            btnAdicionar.Visible = ClsUser.AdicionarFuncionarios();

        }

        private void ListarFuncionario()
        {
            ClsConexao banco = new ClsConexao();

            DataTable dt = banco.executarSQL("exec listarFuncionarios");
            dgvFuncionarios.DataSource = dt;
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {

        }

        private void txtBusca_Enter(object sender, EventArgs e)
        {
            txtBusca.Text = "";
            txtBusca.ForeColor = Color.White;
        }

        private void txtBusca_Leave(object sender, EventArgs e)
        {
            txtBusca.Text = "Buscar funcionário";
            txtBusca.ForeColor = Color.FromArgb(107, 114, 128);
        }
    }
}
