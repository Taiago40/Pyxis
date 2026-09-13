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
    public partial class FrmConversa : Form
    {
        private int idConversa;

        public FrmConversa(int id)
        {
            InitializeComponent();

            idConversa = id;
        }


        public FrmConversa()
        {
            InitializeComponent();
        }
    }
}
