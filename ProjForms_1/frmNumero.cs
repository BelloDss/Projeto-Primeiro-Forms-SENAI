using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjForms_1
{
    public partial class frmNumero : Form
    {
        public frmNumero()
        {
            InitializeComponent();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            string numero = nudNumero.Value.ToString();
            lblNumero.Text = numero;
        }

        private void nudNumero_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
