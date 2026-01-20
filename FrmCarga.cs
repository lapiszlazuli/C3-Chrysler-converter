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
    public partial class FrmCarga : Form
    {
        private int i = 0;

        public FrmCarga()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(1);
            if (i >= 5 && i <= 19)
            {
                label1.Text = "Leyendo información del vehículo";
            }
            else if (i >= 20 && i <= 39)
            {
                label1.Text = "Copiando archivos";
            }
            else if (i >= 40 && i <= 59)
            {
                label1.Text = "Actualizando registros";
            }
            else if (i >= 60 && i <= 79)
            {
                label1.Text = "Convirtiendo";
            }
            else if (i >= 80 && i <= 99)
            {
                label1.Text = "Finalizando conversión";
            }
            else if (i == 100)
            {
                timer1.Stop();
                this.Close();
            }
            i++;
        }

        private void FrmCarga_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}
