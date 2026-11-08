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
    public partial class FrmCadDispositivo : Form
    {
        public event Action DispositivoCadastrado;
        public FrmCadDispositivo()
        {
            InitializeComponent();
        }

        private void FrmCadDispositivo_Load(object sender, EventArgs e)
        {

        }

        private void txtId_Enter(object sender, EventArgs e)
        {
            if (txtId.Text == "Digite id do cliente")
            {
                txtId.Clear();
                txtId.ForeColor = Color.White;
            }

        }

        private void txtId_Leave(object sender, EventArgs e)
        {            
            if(string.IsNullOrWhiteSpace(txtId.Text)){
                txtId.Text = "Digite id do cliente";
                txtId.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void txtNomeDisp_Enter(object sender, EventArgs e)
        {
            if (txtNomeDisp.Text == "Ex: Chave de casa")
            {
                txtNomeDisp.Clear();
                txtNomeDisp.ForeColor = Color.White;
            }
        }

        private void txtNomeDisp_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeDisp.Text))
            {
                txtNomeDisp.Text = "Ex: Chave de casa";
                txtNomeDisp.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void txtDet_Enter(object sender, EventArgs e)
        {
            if(txtDet.Text == "Adicione informações adicionais sobre o dispositivo...")
            {
                txtDet.Clear();
                txtDet.ForeColor = Color.White;
            }
        }

        private void txtDet_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDet.Text))
            {
                txtDet.Text = "Adicione informações adicionais sobre o dispositivo...";
                txtDet.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void btnCad_Click(object sender, EventArgs e)
        {
            ClsConexao conexao = new ClsConexao();

            SqlCommand cmd = new SqlCommand();


            cmd.CommandText = "cadastrarDispositivo";
            cmd.CommandType = CommandType.StoredProcedure;

            int id = Convert.ToInt32(txtId.Text);

            cmd.Parameters.AddWithValue("@idCliente", id);
            cmd.Parameters.AddWithValue("@nomeRast", txtNomeDisp.Text);
            cmd.Parameters.AddWithValue("@descriRast", txtDet.Text);


            conexao.manutencaoDB_Parametros(cmd);


            MessageBox.Show(
                "Dispositivo cadastrado com sucesso!",
                "Cadastro concluído",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            DispositivoCadastrado?.Invoke();
        }

        private void btnCad_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void txtDet_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
