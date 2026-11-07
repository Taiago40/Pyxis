using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PyxisJolyne2
{
    public class ClsVisual
    {
        public static void Desenhar(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.HighQuality;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                area,
                Color.FromArgb(25, 24, 24),
                Color.FromArgb(2, 17, 64),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, area);
            }
        }


        public static void ConfigTextBox(Panel panel, TextBox txt)
        {
            int raio = 12;

            Color corNormal = Color.Gray;
            Color corFoco = Color.DeepSkyBlue;

            void AtualizarBorda()
            {
                using (GraphicsPath caminho = new GraphicsPath())
                {
                    int largura = panel.Width - 1;
                    int altura = panel.Height - 1;
                    int diametro = raio * 2;

                    caminho.AddArc(0, 0, diametro, diametro, 180, 90);
                    caminho.AddArc(largura - diametro, 0, diametro, diametro, 270, 90);
                    caminho.AddArc(largura - diametro, altura - diametro,
                        diametro, diametro, 0, 90);
                    caminho.AddArc(0, altura - diametro,
                        diametro, diametro, 90, 90);

                    caminho.CloseFigure();

                    panel.Region = new Region(caminho);
                }

                panel.Invalidate();
            }

            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int largura = panel.Width - 2;
                int altura = panel.Height - 2;
                int diametro = raio * 2;

                using (GraphicsPath caminho = new GraphicsPath())
                using (Pen caneta = new Pen(
                    txt.Focused ? corFoco : corNormal, 2))
                {
                    caminho.AddArc(1, 1, diametro, diametro, 180, 90);
                    caminho.AddArc(largura - diametro + 1, 1,
                        diametro, diametro, 270, 90);
                    caminho.AddArc(largura - diametro + 1,
                        altura - diametro + 1, diametro, diametro, 0, 90);
                    caminho.AddArc(1, altura - diametro + 1,
                        diametro, diametro, 90, 90);

                    caminho.CloseFigure();

                    e.Graphics.DrawPath(caneta, caminho);
                }
            };

            panel.Resize += (s, e) => AtualizarBorda();

            txt.Enter += (s, e) => panel.Invalidate();
            txt.Leave += (s, e) => panel.Invalidate();

            AtualizarBorda();
        }

        public static void DesenharGradienteBotao(Graphics g, Rectangle area, string texto, Font fonte)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                area,
                ColorTranslator.FromHtml("#194E8B"),
                ColorTranslator.FromHtml("#2398CA"),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(brush, area);
            }

            TextRenderer.DrawText(
                g,
                texto,
                fonte,
                area,
                Color.White,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter
            );
        }
    }
}
