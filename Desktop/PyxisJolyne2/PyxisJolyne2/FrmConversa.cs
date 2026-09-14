using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace PyxisJolyne2
{
    public partial class FrmConversa : Form
    {
        private int idConversa;

        private static readonly HttpClient cliente = new HttpClient();

        private string urlMensagens;

        public FrmConversa(int idConversa)
        {
            InitializeComponent();

            this.idConversa = idConversa;

            urlMensagens =
                "http://localhost:8080/Site/php/cliente/mensagens.php?idConversa="
                + idConversa;

            Load += FrmConversa_Load;
        }

        private async Task CarregarMensagens()
        {
            try
            {
                string resposta = await cliente.GetStringAsync(urlMensagens);

                List<Mensagem> mensagens =
                    JsonConvert.DeserializeObject<List<Mensagem>>(resposta);

                flpMensagens.Controls.Clear();

                foreach (Mensagem mensagem in mensagens)
                {
                    Panel painelMensagem = new Panel();

                    painelMensagem.Width = flpMensagens.ClientSize.Width - 40;
                    painelMensagem.Height = 50;
                    painelMensagem.Margin = new Padding(5);

                    Label lblMensagem = new Label();

                    lblMensagem.Text = mensagem.conteudo;
                    lblMensagem.AutoSize = true;
                    lblMensagem.MaximumSize = new Size(300, 0);

                    lblMensagem.Padding = new Padding(12);
                    lblMensagem.Font = new Font("Arial", 14);

                    if (mensagem.tipoRemetente == "Cliente")
                    {
                        lblMensagem.BackColor = Color.LightGray;

                        lblMensagem.Location = new Point(0, 0);
                    }
                    else if (mensagem.tipoRemetente == "Funcionario")
                    {
                        lblMensagem.BackColor = Color.SlateBlue;

                        lblMensagem.Location = new Point(
                            painelMensagem.Width - lblMensagem.PreferredWidth,
                            0
                        );
                    }

                    painelMensagem.Controls.Add(lblMensagem);
                    flpMensagens.Controls.Add(painelMensagem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar mensagens:\n\n" + ex.Message
                );
            }
        }

        private async Task EnviarMensagem()
        {
            try
            {
                string mensagem = txtMensagem.Text.Trim();

                if (mensagem == "")
                {
                    return;
                }

                var dados = new Dictionary<string, string>
                {
                    { "idConversa", idConversa.ToString() },
                    { "mensagem", mensagem }
                };

                var conteudo = new FormUrlEncodedContent(dados);

                HttpResponseMessage resposta = await cliente.PostAsync(
                    "http://localhost:8080/Site/php/funcionario/enviar.php",
                    conteudo
                );

                string respostaTexto = await resposta.Content.ReadAsStringAsync();

                txtMensagem.Clear();

                await CarregarMensagens();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao enviar mensagem:\n\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void FrmConversa_Load(object sender, EventArgs e)
        {
            await CarregarMensagens();

            timer1.Start();
        }

        private void flpMensagens_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            await EnviarMensagem();
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            await CarregarMensagens();
        }
    }
}
