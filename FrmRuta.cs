using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Converter
{
    public partial class FrmRuta : Form
    {
        public FrmRuta()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (fbdRuta.ShowDialog() == DialogResult.OK)
            {
                lblRuta.Text = fbdRuta.SelectedPath;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Ruta = lblRuta.Text.ToString();
            Properties.Settings.Default.Save();
            this.Close();
        }

        private void FrmRuta_Load(object sender, EventArgs e)
        {
            lblRuta.Text = Properties.Settings.Default.Ruta;
        }
    }
}
