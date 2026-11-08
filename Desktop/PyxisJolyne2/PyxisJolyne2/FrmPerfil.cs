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
    public partial class FrmPerfil : Form
    {
        public FrmPerfil()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblUsuFunc_Click(object sender, EventArgs e)
        {

        }

        private void CarregarPerfil()
        {
            ClsConexao conexao = new ClsConexao();

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "listarFuncionario";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idFuncionario", ClsUser.Id);

            DataTable dt = conexao.exSQLParametros(cmd);

            if (dt != null && dt.Rows.Count > 0)
            {
                lblFuncID.Text = dt.Rows[0]["ID"].ToString();
                lblNomeFunc.Text = dt.Rows[0]["nomeFunc"].ToString();
                lblUsuFunc.Text = dt.Rows[0]["usuarioFunc"].ToString();
                lblDtFunc.Text = Convert.ToDateTime(dt.Rows[0]["dataNasc"]).ToString("dd/MM/yyyy");
                lblCepFunc.Text = dt.Rows[0]["cepFunc"].ToString();
                lblTelFunc.Text = dt.Rows[0]["telefoneFunc"].ToString();
                lblEmailFunc.Text = dt.Rows[0]["emailFunc"].ToString();
            }
        }

        private void FrmPerfil_Load(object sender, EventArgs e)
        {
            CarregarPerfil();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlInfo_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control item in flpInfo.Controls)
            {
                item.Width = flpInfo.ClientSize.Width
                             - flpInfo.Padding.Horizontal
                             - SystemInformation.VerticalScrollBarWidth;
            }
        }

        private void pnlUsuario_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmPerfil_SizeChanged(object sender, EventArgs e)
        {
            btnEditar.Location = new Point(
                btnEditar.Location.X,
                pnlInfo.Bottom + 10
            );
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            using (FrmEditarPerfil formulario = new FrmEditarPerfil())
            {
                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    CarregarPerfil();
                }
            }

        }
    }
}
