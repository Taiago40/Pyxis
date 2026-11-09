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
        private DataTable tabelaFuncionarios;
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

            tabelaFuncionarios = dt;
            dgvFuncionarios.DataSource = dt;

            lblTotal.Text = dt.Rows.Count.ToString();
            lblAtivos.Text = dt.Rows.Count.ToString();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            using (FrmAdicionarFunc formulario = new FrmAdicionarFunc())
            {
                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    ListarFuncionario();
                }
            }
        }

        private void txtBusca_Enter(object sender, EventArgs e)
        {
            if(txtBusca.Text == "Buscar funcionário...")
            {
                txtBusca.Clear();
                txtBusca.ForeColor = Color.White;
            }
        }

        private void txtBusca_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusca.Text))
            {
                txtBusca.Text = "Buscar funcionário";
                txtBusca.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            if (tabelaFuncionarios == null)
                return;

            string busca = txtBusca.Text.Trim();

            if (busca == "Busca por id, nome, localização...")
                busca = "";

            if (busca == "")
            {
                dgvFuncionarios.DataSource = tabelaFuncionarios;
                return;
            }

            busca = busca.Replace("'", "''");

            DataView filtro = new DataView(tabelaFuncionarios);

            filtro.RowFilter =
                $"Convert([ID], 'System.String') LIKE '%{busca}%' " +
                $"OR [Nome] LIKE '%{busca}%'";

            dgvFuncionarios.DataSource = filtro;
        }
    }
}
