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

        private void FrmPerfil_Load(object sender, EventArgs e)
        {
            ClsConexao conexao = new ClsConexao();

            SqlCommand cmd = new SqlCommand();

            //cmd.CommandText = "listarFuncionario";
            //cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.AddWithValue("@idFuncionario", ClsUser.Id);

            //DataTable dt = conexao.exSQLParametros(cmd);



            //cmd.Parameters.AddWithValue("@loginFunc", txtEmail.Text);
        }
    }
}
