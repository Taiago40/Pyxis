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
    public partial class FrmAdicionarFunc : Form
    {
        public FrmAdicionarFunc()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdicionarFunc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeFunc.Text) ||
            string.IsNullOrWhiteSpace(txtUsuFunc.Text) ||
            string.IsNullOrWhiteSpace(txtSenha.Text) ||
            string.IsNullOrWhiteSpace(txtIdCargo.Text) ||
            string.IsNullOrWhiteSpace(txtCep.Text) ||
            string.IsNullOrWhiteSpace(txtTelFunc.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show(
                        "Preencha todos os campos.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
            }

                if (!int.TryParse(txtIdCargo.Text.Trim(), out int idCargo))
                {
                    MessageBox.Show("Informe um ID de cargo válido.");
                    return;
                }

                try
                {
                    ClsConexao conexao = new ClsConexao();

                    using (SqlCommand comando = new SqlCommand("cadastrarFuncionario"))
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.Add("@idCargo", SqlDbType.Int).Value = idCargo;
                        comando.Parameters.Add("@nomeFunc", SqlDbType.VarChar, 40).Value = txtNomeFunc.Text.Trim();
                        comando.Parameters.Add("@usuarioFunc", SqlDbType.VarChar, 20).Value = txtUsuFunc.Text.Trim();
                        comando.Parameters.Add("@senhaFunc", SqlDbType.VarChar, 20).Value = txtSenha.Text;
                        comando.Parameters.Add("@cepFunc", SqlDbType.VarChar, 10).Value = txtCep.Text.Trim();
                        comando.Parameters.Add("@telefoneFunc", SqlDbType.VarChar, 15).Value = txtTelFunc.Text.Trim();
                        comando.Parameters.Add("@emailFunc", SqlDbType.VarChar, 40).Value = txtEmail.Text.Trim();

                        DataTable resultado = conexao.exSQLParametros(comando);

                        if (resultado != null &&
                            resultado.Rows.Count > 0 &&
                            resultado.Columns.Contains("NovoID"))
                        {
                            int novoID = Convert.ToInt32(resultado.Rows[0]["NovoID"]);

                            MessageBox.Show(
                                "Funcionário cadastrado com sucesso!\nID: " + novoID,
                                "Cadastro concluído",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Não foi possível confirmar o cadastro.",
                                "Erro",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erro ao cadastrar funcionário:\n" + ex.Message,
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCep_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
