using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjemploLENAU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAnalisisLexico_Click(object sender, EventArgs e)
        {
            string strErrores = "";
            DataTable dtLexico = clsLexico.Lexico(txtCodigo.Text, ref strErrores);
            dgvTokens.DataSource = dtLexico;
            txtLogLexico.Text = strErrores;
        }
    }
}
