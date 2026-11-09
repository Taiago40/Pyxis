using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PyxisJolyne2
{
    public partial class FrmInicio : Form
    {
        private Form frmAtivo;
        private DataTable tabelaDispositivos;
        public FrmInicio()
        {
            InitializeComponent(); 
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {
            ListarDispositivos();

            //Acessos
            btnCadDispositivo.Visible = ClsUser.AcessarDispositivo();
            btnPedidos.Visible = ClsUser.AcessarPedido();
            btnSuporte.Visible = ClsUser.AcessarSuporte();



        }

        private void ListarDispositivos()
        {
            ClsConexao banco = new ClsConexao();

            DataTable dt = banco.executarSQL("exec listarDispositivos");

            tabelaDispositivos = dt;
            dgvDispositivos.DataSource = dt;

            lblTotal.Text = dt.Rows.Count.ToString();
            lblAtivos.Text = dt.Rows.Count.ToString();
        }

        private void FormShow(Form frm)
        {
            ActiveFormClose();
            frmDashboard.Visible = false;
            frmAtivo = frm;
            frm.TopLevel = false;
            frm.Dock = DockStyle.Fill;
            pnlForm.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void ActiveFormClose()
        {
            if (frmAtivo != null)
            {
                frmAtivo.Close();
            }
        }

        private void ActiveButton(Button frmAtivo)
        {
            foreach (Control ctrl in pnlMenu.Controls)
            {
                ctrl.ForeColor = Color.FromArgb(107, 114, 128);
                ctrl.BackColor = Color.Black;
            }

            frmAtivo.ForeColor = Color.White;
            frmAtivo.BackColor = Color.FromArgb(15, 56, 148);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ActiveButton(btnDashboard);
            ActiveFormClose();

            frmDashboard.Visible = true;
            frmDashboard.BringToFront();
        }

        private void btnCadDispositivo_Click(object sender, EventArgs e)
        {
            ActiveButton(btnCadDispositivo);

            FrmCadDispositivo frm = new FrmCadDispositivo();

            frm.DispositivoCadastrado += () =>
            {
                ListarDispositivos();
            };

            FormShow(frm);
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            ActiveButton(btnPedidos);
            FormShow(new FrmPedidos());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            ActiveButton(btnClientes);
            FormShow(new FrmClientes());
        }

        private void btnSuporte_Click(object sender, EventArgs e)
        {
            ActiveButton(btnSuporte);
            FormShow(new FrmSuporte());
        }

        private void btnFuncionarios_Click(object sender, EventArgs e)
        {
            ActiveButton(btnFuncionarios);
            FormShow(new FrmFuncionarios());
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            ActiveButton(btnPerfil);
            FormShow(new FrmPerfil());
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            ActiveButton(btnSair);
            ActiveFormClose();
            Application.Exit();
        }

        public void AbrirConversa(int idConversa, string nomeCliente)
        {
            FormShow(new FrmConversa(idConversa, nomeCliente));
        }

        private void txtBusca_Enter(object sender, EventArgs e)
        {
            if (txtBusca.Text == "Busca por id ou nome")
            {
                txtBusca.Clear();
                txtBusca.ForeColor = Color.White;
            }
        }

        private void txtBusca_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusca.Text))
            {
                txtBusca.Text = "Busca por id ou nome";
                txtBusca.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void pnlForm_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            if (tabelaDispositivos == null)
                return;

            string busca = txtBusca.Text.Trim();

            if (busca == "Busca por id ou nome")
                busca = "";

            if (busca == "")
            {
                dgvDispositivos.DataSource = tabelaDispositivos;
                return;
            }

            busca = busca.Replace("'", "''");

            DataView filtro = new DataView(tabelaDispositivos);

            filtro.RowFilter =
                $"Convert([ID do dispositivo], 'System.String') LIKE '%{busca}%' " +
                $"OR [Nome Rastreador] LIKE '%{busca}%'";

            dgvDispositivos.DataSource = filtro;
        }
    }
}
