using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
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

            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            this.UpdateStyles();

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(25, 24, 24),
                Color.FromArgb(2, 17, 64),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            //panel1.BackColor = Color.FromArgb(45, 62, 84); // estilo dark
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

                    MessageBox.Show("Bem-vindo!");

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
            if(txtEmail.Text == "seu@gmail.com")
            {
                txtEmail.Clear();
                txtEmail.ForeColor = Color.White;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { 
                txtEmail.Text = "seu@gmail.com";
                txtEmail.ForeColor = Color.FromArgb(107, 114, 128);            
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
