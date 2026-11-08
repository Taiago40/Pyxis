using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PyxisJolyne2
{
    public partial class FrmSuporte : Form
    {
        private static readonly HttpClient cliente = new HttpClient();

        private readonly string urlConversas =
            "http://localhost/Site/php/funcionario/conversas.php";

        private bool carregando = false;

        public FrmSuporte()
        {
            InitializeComponent();
        }

        private async void FrmSuporte_Load(object sender, EventArgs e)
        {
            flpConversas.FlowDirection = FlowDirection.TopDown;
            flpConversas.WrapContents = false;
            flpConversas.AutoScroll = true;
            flpConversas.BackColor = Color.FromArgb(7, 14, 38);

            timerConversas.Interval = 5000;

            await CarregarConversas();

            timerConversas.Start();
        }

        private async Task CarregarConversas()
        {
            if (carregando)
                return;

            carregando = true;

            try
            {
                string json = await cliente.GetStringAsync(urlConversas);

                List<Conversa> conversas =
                    JsonConvert.DeserializeObject<List<Conversa>>(json)
                    ?? new List<Conversa>();

                conversas = conversas
                .Where(c => !string.IsNullOrWhiteSpace(c.ultimaMensagem))
                .ToList();
                // Evita recriar os cartões se a lista não mudou.
                string assinatura = string.Join("|",
                    conversas.Select(c =>
                        $"{c.idConversa}:{c.nomeCliente}:" +
                        $"{c.statusConversa}:{c.ultimaMensagem}"));

                if (assinatura == ultimaAssinatura)
                    return;

                ultimaAssinatura = assinatura;

                flpConversas.SuspendLayout();
                flpConversas.Controls.Clear();

                foreach (Conversa conversa in conversas)
                {
                    Panel cartao = CriarCartao(conversa);
                    flpConversas.Controls.Add(cartao);
                }
            }
            catch (Exception)
            {
                // Evita abrir uma janela de erro a cada atualização.
                // Você pode registrar o erro em um log, se necessário.
            }
            finally
            {
                flpConversas.ResumeLayout(true);
                carregando = false;
            }
        }

        private string ultimaAssinatura = null;

        private Panel CriarCartao(Conversa conversa)
        {
            Panel cartao = new Panel();

            cartao.Width = Math.Max(
                200, flpConversas.ClientSize.Width - 30);

            cartao.Height = 88;
            cartao.Margin = new Padding(7, 5, 7, 5);
            cartao.Padding = new Padding(14);
            cartao.BackColor = Color.FromArgb(27, 41, 59);
            cartao.Cursor = Cursors.Hand;
            cartao.Tag = conversa.idConversa;

            Label lblInicial = new Label();
            string nome = string.IsNullOrWhiteSpace(conversa.nomeCliente)
                ? "Cliente"
                : conversa.nomeCliente.Trim();

            lblInicial.Text = nome.Substring(0, 1).ToUpper();
            lblInicial.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblInicial.ForeColor = Color.White;
            lblInicial.BackColor = Color.FromArgb(7, 89, 133);
            lblInicial.TextAlign = ContentAlignment.MiddleCenter;
            lblInicial.SetBounds(10, 18, 42, 42);

            Label lblNome = new Label();
            lblNome.Text = nome;
            lblNome.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblNome.ForeColor = Color.FromArgb(241, 245, 249);
            lblNome.AutoEllipsis = true;
            lblNome.SetBounds(66, 12, cartao.Width - 90, 26);

            Label lblMensagem = new Label();
            lblMensagem.Text = string.IsNullOrWhiteSpace(conversa.ultimaMensagem)
                ? "Nenhuma mensagem ainda"
                : conversa.ultimaMensagem;

            lblMensagem.Font = new Font("Segoe UI", 10);
            lblMensagem.ForeColor = Color.FromArgb(148, 163, 184);
            lblMensagem.AutoEllipsis = true;
            lblMensagem.SetBounds(66, 42, cartao.Width - 90, 22);

            cartao.Controls.Add(lblInicial);
            cartao.Controls.Add(lblNome);
            cartao.Controls.Add(lblMensagem);

            // Clicar em qualquer parte do cartão abre a conversa.
            cartao.Click += Cartao_Click;
            lblInicial.Click += Cartao_Click;
            lblNome.Click += Cartao_Click;
            lblMensagem.Click += Cartao_Click;

            // Efeito visual ao passar o mouse.
            cartao.MouseEnter += (s, e) =>
                cartao.BackColor = Color.FromArgb(35, 55, 76);

            cartao.MouseLeave += (s, e) =>
                cartao.BackColor = Color.FromArgb(27, 41, 59);

            return cartao;
        }

        private void Cartao_Click(object sender, EventArgs e)
        {
            Control controle = sender as Control;

            if (controle == null)
                return;

            Panel cartao = controle as Panel ?? controle.Parent as Panel;

            if (cartao == null || !(cartao.Tag is int))
                return;

            int idConversa = (int)cartao.Tag;

            // Recupera o nome que já está no cartão.
            Label lblNome = cartao.Controls
                .OfType<Label>()
                .FirstOrDefault(lbl => lbl.Location.X == 64
                                    && lbl.Location.Y == 12);

            string nomeCliente = lblNome?.Text ?? "Cliente";

            FrmInicio inicio = this.ParentForm as FrmInicio;

            if (inicio != null)
                inicio.AbrirConversa(idConversa, nomeCliente);
        }


        private async void timerConversas_Tick(object sender, EventArgs e)
        {
            await CarregarConversas();
        }

        private void flpConversas_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control controle in flpConversas.Controls)
            {
                controle.Width = Math.Max(
                    200, flpConversas.ClientSize.Width - 34);
            }
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnlConversa_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblUltMsg_Click(object sender, EventArgs e)
        {

        }
    }

      
}
