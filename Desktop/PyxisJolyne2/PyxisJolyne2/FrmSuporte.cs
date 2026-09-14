using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PyxisJolyne2
{
    public partial class FrmSuporte : Form
    {

        public FrmSuporte()
        {
            InitializeComponent();
        }

        

        private void FrmSuporte_Load(object sender, EventArgs e)
        {
            /*
            Panel painel = new Panel();

            painel.Height = 80;
            painel.Width = flpConversas.ClientSize.Width - 10;

            flpConversas.Controls.Add(painel);

            //2
            private void flpConversas_SizeChanged(object sender, EventArgs e)
            {
                foreach (Panel painel in flpConversas.Controls)
                {
                    painel.Width = flpConversas.ClientSize.Width - 10;
                }
            }*/
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnlConversa_Click(object sender, EventArgs e)
        {
            FrmInicio inicio = (FrmInicio)this.ParentForm;

            inicio.AbrirConversa(1);
        }

        private void pnlConversa_Paint(object sender, PaintEventArgs e)
        {

        }
    }

      
}
