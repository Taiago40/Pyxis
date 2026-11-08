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
    public partial class FrmEditarPerfil : Form
    {
        public FrmEditarPerfil()
        {
            InitializeComponent();
        }

        private void CarregarDados()
        {
            ClsConexao conexao = new ClsConexao();


            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "listarFuncionario";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@idFuncionario", ClsUser.Id);

            DataTable dt = conexao.exSQLParametros(cmd);

            if (dt != null && dt.Rows.Count > 0)
            {
                txtNomeFunc.Text = dt.Rows[0]["nomeFunc"].ToString();
                txtUsuFunc.Text = dt.Rows[0]["usuarioFunc"].ToString();
                txtCep.Text = dt.Rows[0]["cepFunc"].ToString();
                txtTelFunc.Text = dt.Rows[0]["telefoneFunc"].ToString();
                txtEmail.Text = dt.Rows[0]["emailFunc"].ToString();
            }
            else
            {
                MessageBox.Show("Não foi possível carregar os dados do funcionário.");
                this.Close();
                return;
            }


            SqlCommand cmdSenha = new SqlCommand();

            cmdSenha.CommandText = "SELECT senhaFunc FROM tblFuncionario WHERE idFuncionario = @idFuncionario";
            cmdSenha.CommandType = CommandType.Text;
            cmdSenha.Parameters.AddWithValue("@idFuncionario", ClsUser.Id);

            DataTable dtSenha = conexao.exSQLParametros(cmdSenha);

            if (dtSenha != null && dtSenha.Rows.Count > 0)
            {
                txtSenha.Text = dtSenha.Rows[0]["senhaFunc"].ToString();
            }
        }

        private void FrmEditarPerfil_Load(object sender, EventArgs e)
        {
            CarregarDados();

            txtIdCargo.Text = ClsUser.IdCargo.ToString();
            txtIdCargo.ReadOnly = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeFunc.Text) ||
                string.IsNullOrWhiteSpace(txtUsuFunc.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text) ||
                string.IsNullOrWhiteSpace(txtCep.Text) ||
                string.IsNullOrWhiteSpace(txtTelFunc.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            ClsConexao conexao = new ClsConexao();

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "atualizarFuncionario";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idFuncionario", ClsUser.Id);
            cmd.Parameters.AddWithValue("@idCargo", ClsUser.IdCargo);
            cmd.Parameters.AddWithValue("@nomeFunc", txtNomeFunc.Text);
            cmd.Parameters.AddWithValue("@usuarioFunc", txtUsuFunc.Text);
            cmd.Parameters.AddWithValue("@senhaFunc", txtSenha.Text);
            cmd.Parameters.AddWithValue("@cepFunc", txtCep.Text);
            cmd.Parameters.AddWithValue("@telefoneFunc", txtTelFunc.Text);
            cmd.Parameters.AddWithValue("@emailFunc", txtEmail.Text);

            DataTable dt = conexao.exSQLParametros(cmd);

            if (dt != null && dt.Rows.Count > 0)
            {
                MessageBox.Show(dt.Rows[0]["Status"].ToString());

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Não foi possível atualizar os dados.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
