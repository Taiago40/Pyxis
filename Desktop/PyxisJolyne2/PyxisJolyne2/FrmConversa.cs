
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Linq;

namespace PyxisJolyne2
{
    public partial class FrmConversa : Form
    {
        private int idConversa;
        private static readonly HttpClient cliente = new HttpClient();
        private string urlMensagens;
        private bool carregandoMensagens = false;
        private string assinaturaMensagens = null;

        public FrmConversa(int idConversa, string nomeCliente)
        {
            InitializeComponent();

            this.idConversa = idConversa;
            lblNomeCliente.Text = nomeCliente;

            urlMensagens =
                "http://localhost/Site/php/cliente/mensagens.php?idConversa="
                + idConversa;

            Load += FrmConversa_Load;
        }

        private async Task CarregarMensagens()
        {
            if (carregandoMensagens)
                return;

            carregandoMensagens = true;

            try
            {
                string resposta = await cliente.GetStringAsync(urlMensagens);

                List<ClsMensagem> mensagens =
                    JsonConvert.DeserializeObject<List<ClsMensagem>>(resposta);

                if (mensagens == null)
                    return;

                string assinatura = string.Join("\n",
                    mensagens.Select(m =>
                        (m.conteudo ?? "") + "|" +
                        (m.tipoRemetente ?? "") + "|" +
                        (m.dataEnvio ?? "")
                    )
                );

                if (assinatura == assinaturaMensagens)
                    return;

                assinaturaMensagens = assinatura;

                flpMensagens.SuspendLayout();

                try
                {
                    foreach (Control controle in flpMensagens.Controls)
                        controle.Dispose();

                    flpMensagens.Controls.Clear();

                    foreach (ClsMensagem mensagem in mensagens)
                    {
                        Panel painelMensagem = new Panel();

                        painelMensagem.Width =
                            Math.Max(100, flpMensagens.ClientSize.Width - 40);

                        painelMensagem.Margin = new Padding(5);

                        Label lblMensagem = new Label();

                        lblMensagem.Text = mensagem.conteudo;
                        lblMensagem.AutoSize = true;
                        lblMensagem.MaximumSize = new Size(300, 0);
                        lblMensagem.Padding = new Padding(12);
                        lblMensagem.Font = new Font("Arial", 14);

                        if (mensagem.tipoRemetente == "Cliente")
                        {
                            lblMensagem.BackColor =
                                ColorTranslator.FromHtml("#2a384d");

                            lblMensagem.ForeColor = Color.White;
                            lblMensagem.TextAlign = ContentAlignment.MiddleLeft;

                            lblMensagem.Location = new Point(0, 0);
                        }
                        else
                        {
                            lblMensagem.BackColor =
                                ColorTranslator.FromHtml("#075985");

                            lblMensagem.ForeColor = Color.White;
                            lblMensagem.TextAlign = ContentAlignment.MiddleLeft;

                            lblMensagem.Location = new Point(
                                Math.Max(
                                    0,
                                    painelMensagem.Width - lblMensagem.PreferredWidth
                                ),
                                0
                            );
                        }

                        painelMensagem.Controls.Add(lblMensagem);

                        painelMensagem.Height =
                            lblMensagem.PreferredHeight + 10;

                        flpMensagens.Controls.Add(painelMensagem);
                    }
                }
                finally
                {
                    flpMensagens.ResumeLayout(true);
                }

                flpMensagens.PerformLayout();

                if (flpMensagens.Controls.Count > 0)
                {
                    flpMensagens.ScrollControlIntoView(
                        flpMensagens.Controls[
                            flpMensagens.Controls.Count - 1
                        ]
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Erro ao carregar mensagens: " + ex.Message
                );
            }
            finally
            {
                carregandoMensagens = false;
            }
        }

        private async Task EnviarMensagem()
        {
            try
            {
                string mensagem = txtMensagem.Text.Trim();

                if (mensagem == "")
                    return;

                var dados = new Dictionary<string, string>
                {
                    { "idConversa", idConversa.ToString() },
                    { "mensagem", mensagem }
                };

                var conteudo = new FormUrlEncodedContent(dados);

                HttpResponseMessage resposta = await cliente.PostAsync(
                    "http://localhost/Site/php/funcionario/enviar.php",
                    conteudo
                );

                string respostaTexto =
                    await resposta.Content.ReadAsStringAsync();

                if (!resposta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Não foi possível enviar a mensagem.\n" + respostaTexto
                    );

                    return;
                }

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

        private void txtMensagem_Enter(object sender, EventArgs e)
        {
            if (txtMensagem.Text == "Digite sua mensagem...")
            {
                txtMensagem.Clear();
                txtMensagem.ForeColor = Color.White;
            }
        }

        private void txtMensagem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMensagem.Text))
            {
                txtMensagem.Text = "Digite sua mensagem...";
                txtMensagem.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }
    }
}
