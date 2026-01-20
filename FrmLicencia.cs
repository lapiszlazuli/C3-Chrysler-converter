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
    public partial class FrmLicencia : Form
    {
        private ClsHardware _hardware;
        private ClsCodigo _codigo;
        private ClsEmail _email;

        public FrmLicencia()
        {
            InitializeComponent();
        }

        private void FrmLicencia_Load(object sender, EventArgs e)
        {
            //String X = Properties.Settings.Default.CodigoOriginal;
            //if (Properties.Settings.Default.CodigoOriginal == Properties.Settings.Default.CodigoIngresado)
            //{
            //    FrmPrincipal x = new FrmPrincipal();
            //    x.ShowDialog();
            //    this.Hide();
            //}
        }

        private void btnSolicitar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Introduzca su información", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _hardware = new ClsHardware();
                _codigo = new ClsCodigo(_hardware);
                Properties.Settings.Default.CodigoOriginal = _codigo.Codigo;
                Properties.Settings.Default.Usuario = txtNombre.Text.ToString();
                Properties.Settings.Default.Email = txtEmail.Text.ToString();
                Properties.Settings.Default.Save();
                EnviarMail();
                Application.Exit();
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            panel2.BringToFront();
            panel2.Visible = true;
            panel1.SendToBack();
            panel1.Visible = false;
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {
            if (txt1.Text.ToString().Length == 5)
            {
                txt2.Focus();
            }
        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {
            if (txt2.Text.ToString().Length == 5)
            {
                txt3.Focus();
            }
            else if (txt2.Text.ToString().Length == 0)
            {
                txt1.Focus();
            }
        }

        private void txt3_TextChanged(object sender, EventArgs e)
        {
            if (txt3.Text.ToString().Length == 5)
            {
                txt4.Focus();
            }
            else if (txt3.Text.ToString().Length == 0)
            {
                txt2.Focus();
            }
        }

        private void txt4_TextChanged(object sender, EventArgs e)
        {
            if (txt4.Text.ToString().Length == 5)
            {
                txt5.Focus();
            }
            else if (txt4.Text.ToString().Length == 0)
            {
                txt3.Focus();
            }
        }

        private void txt5_TextChanged(object sender, EventArgs e)
        {
            if (txt5.Text.ToString().Length == 0)
            {
                txt4.Focus();
            }
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {
            string xx = Properties.Settings.Default.CodigoOriginal;
            string codigoingresado = txt1.Text.ToString() + txt2.Text.ToString() + txt3.Text.ToString() + txt4.Text.ToString() + txt5.Text.ToString();
            if (codigoingresado == Properties.Settings.Default.CodigoOriginal)
            {
                Properties.Settings.Default.CodigoIngresado = codigoingresado;
                Properties.Settings.Default.Ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\Calibraciones C3";
                Properties.Settings.Default.Save();
                Application.Restart();
            }
            else
            {
                MessageBox.Show("El código de activación es incorrecto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult uno = MessageBox.Show("¿Seguro que desea cancelar?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (uno == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void EnviarMail()
        {
            _email = new ClsEmail();
            //_email.credenciales("c3chryslerconverter@gmail.com", "Computadorasc3", 587, "smtp.gmail.com", true);
            //_email.credenciales("c3automotivesoftware@hotmail.com", "Convertidor01.", 587, "smtp.live.com", true);
            _email.credenciales("c3@computadorasdiaz.com.mx", "CompuIntel-10", 587, "smtp.computadorasdiaz.com.mx", false);
            string cuerpo = "Información para generar código: " + _codigo.Codigo + ", " + _codigo.Codigoplanp + ", " + txtNombre.Text.ToString() + ", " + txtEmail.Text.ToString();
            if (_email.EnvarMail("c3chryslerconverter@gmail.com", "C3 Automotive Software", "Solicitud de código de activación", cuerpo))
            {
                MessageBox.Show("Su solicitud se ha realizado con éxito, estará recibiendo su codigo de activación dentro de las próximas 24 horas", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Fallo en la solicitud, compruebe su conexión a internet e intentelo más tarde", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(_codigo.Codigo);
        }
    }
}
