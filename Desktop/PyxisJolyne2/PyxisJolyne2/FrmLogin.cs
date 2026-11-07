using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PyxisJolyne2
{
    public partial class FrmLogin : Form
    {
        
        public FrmLogin()
        {
            InitializeComponent();

            btnEntrar.MouseEnter += (s, e) =>
            {
                btnEntrar.BackColor = Color.FromArgb(0, 150, 200);
            };

            btnEntrar.MouseLeave += (s, e) =>
            {
                btnEntrar.BackColor = Color.FromArgb(0, 191, 255);
            };

            this.AcceptButton = btnEntrar;

            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            ClsVisual.Desenhar(e.Graphics, this.ClientRectangle);
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            ClsConexao banco = new ClsConexao();

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "loginUsuFunc";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@loginFunc", txtEmail.Text);
            cmd.Parameters.AddWithValue("@senhaFunc", txtSenha.Text);

            DataTable dt = banco.exSQLParametros(cmd);

            if (dt != null && dt.Rows.Count > 0)
            {
                string resultado = dt.Rows[0]["logger"].ToString();

                if (resultado == "Login válido")
                {
                    ClsUser.Id = Convert.ToInt32(dt.Rows[0]["idFuncionario"]); 
                    ClsUser.IdCargo = Convert.ToInt32(dt.Rows[0]["idCargo"]);


                    FrmInicio formInicio = new FrmInicio();
                    this.Hide();
                    formInicio.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha incorretos.");
                }
            }
            
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            
        }

        private void txtSenha_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtSenha_Leave(object sender, EventArgs e)
        {
            
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnEntrar.Focus();
                e.SuppressKeyPress = true;
            }
        }
    }
}
