using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Converter
{
    public partial class FrmPrincipal : Form
    {
        private ClsCaso _caso;
        private ClsConversion _conversion;
        private ClsDocumento _documento;
        private List<ClsCaso> _casos;
        private bool _estatus = false;
        private bool _fespecial = false;
        private string[] _rutas = new string[3]; 

        public FrmPrincipal()
        {
            InitializeComponent();
            _caso = new ClsCaso();
            _conversion = new ClsConversion();
            _casos = _caso.LeerCasos();
            _documento = new ClsDocumento(Environment.CurrentDirectory);
            //MessageBox.Show(Application.ExecutablePath);
            //MessageBox.Show(_documento.RutaDoc);
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            if (_casos.Count == 0)
            {
                if (_caso.Crear() == false)
                {
                    MessageBox.Show("El programa no puede funcionar debido a que faltan algunos archivos del sistema, contacte al soporte técnico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
            }
            ComprobarCasos();
            Enviar();
            //wbPrincipal.Navigate("https://techauthorityonlinedemo.extra.chrysler.com/service/mds2002/flash/jsp/J2534OldMain.jsp");
        }

        private void ComprobarCasos()
        {
            foreach (var item in _casos)
            {
                if (item.Estado == "2")
                {
                    DialogResult res = MessageBox.Show("¿La conversión realizada anteriormente de " + item.Nuevo + " a " + item.Original + " fue funcional en el auto? \nEn caso de que no este seguro omita este mensaje presionando Cancelar", "Pregunta", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (res == DialogResult.Yes)
                        item.Estado = "1";
                    else if (res == DialogResult.No)
                        item.Estado = "0";
                }
            }
        }

        private void  Enviar()
        {
            try
            {
                if (_casos.Count % 15 == 0 && _casos.Count != 0)
                {
                    ClsEmail licencia = new ClsEmail();
                    licencia.credenciales("c3automotivesoftware@fullecus.com", "Convertidor01.", 587, "smtp.ipower.com", true);
                    string cuerpo = null;
                    foreach (var item in _casos)
                    {
                        cuerpo = cuerpo + item.Original + "," + item.Nuevo + "," + item.Estado + ", ";
                    }
                    licencia.EnvarMail("c3chryslerconverter@gmail.com", "C3 Automotive Software", "Base de datos actual de " + Properties.Settings.Default.Usuario, cuerpo);
                }
            }
            catch (Exception) { }
        }

        private void txtNumoriginal_Leave(object sender, EventArgs e)
        {
             if (txtNumoriginal.Text != "")
            {
                try
                {
                    lblRuta.Text = "...";
                    _conversion.Numoriginal = txtNumoriginal.Text.ToString();
                    FrmNube srch = new FrmNube();
                    _conversion.Aflpart = srch.ShowDialog(Properties.Settings.Default.Ruta, _conversion.Numoriginal.Substring(0,8), "flpart");
                    string aa = Properties.Settings.Default.Ruta;
                    _conversion.Ruta = Path.GetDirectoryName(_conversion.Aflpart);
                    srch.Close();       
                    if (_conversion.Ruta != null)
                    {
                        lblRuta.Text = _conversion.Ruta;
                        _estatus = true;
                    }
                    else
                    {
                        _estatus = false;
                        MessageBox.Show("La calibración no se encontro en su base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtNumoriginal.Text = "";
                    }
                }
                catch (Exception)
                {
                    _estatus = false;
                    MessageBox.Show("La calibración no se encontro en su base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtNumoriginal .Text = "";
                }
            }
        }

        private void lblRuta_TextChanged(object sender, EventArgs e)
        {
            if (lblRuta.Text != "...")
            {
                try
                {
                    //string[] arch = Directory.GetFiles(@"" + lblRuta.Text.ToString(), "*.flpart");
                    string result = Path.GetFileName(_conversion.Aflpart);
                    _conversion.Numoriginal = result.Substring(0, 8);
                    DirectoryInfo d = new DirectoryInfo(lblRuta.Text);
                    foreach (var item in d.GetFiles(Path.GetFileNameWithoutExtension(_conversion.Aflpart)+".flbin"))
                    {
                        _conversion.Aflbin = item.FullName;
                    }
                    foreach (var item in d.GetFiles(Path.GetFileNameWithoutExtension(_conversion.Aflpart) + ".efd"))
                    {
                        _conversion.Aflbin = item.FullName;
                    }
                    _conversion.Ruta = lblRuta.Text;
                    if (_conversion.Aflbin != null)
                    {
                        _estatus = true;
                    }
                    else
                    {
                        MessageBox.Show("La ruta seleccionada no cuenta con los archivos necesarios para hacer la conversión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception)
                {
                    _estatus = false;
                    MessageBox.Show("La ruta seleccionada no cuenta con los archivos necesarios para hacer la conversión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                lblRuta.Text = "...";
                _conversion.Aflpart = openFileDialog1.FileName;
                lblRuta.Text = Path.GetDirectoryName(openFileDialog1.FileName);   
            }
            /*
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                lblRuta.Text = "...";
                lblRuta.Text = folderBrowserDialog1.SelectedPath;
            }
            */
        }

        private void txtNumnuevo_Leave(object sender, EventArgs e)
        {
            if (txtNumnuevo.Text != "")
            {
                _conversion.Numnuevo = txtNumnuevo.Text.ToString();
                if (_estatus)
                {
                    if (txtNumnuevo.Text.Length == 10 || txtNumnuevo.Text.Length == 8)
                    {
                        btnConvertir.Enabled = true;
                    }
                    else
                    {
                        _estatus = false;
                        MessageBox.Show("Sólo puedes convertir módulos con numeros de parte de 8 y 10 dígitos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtNumnuevo.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("Debes selecccionar una ruta válida para continuar con la conversión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            if (_estatus)
            {
                comprobar_caso();
            }
            else
            {
                MessageBox.Show("Debe completar los requisitos anteriores para poder convertir el módulo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comprobar_caso()
        {
            string org = _documento.Info(_conversion.Numoriginal);
            string nw = _documento.Info(_conversion.Numnuevo);
            string estado = null;
            bool encontrado = true;
            try
            {
                estado = _casos.Find(x => x.Original.Contains(_conversion.Numoriginal) && x.Nuevo.Contains(_conversion.Numnuevo.Substring(0, 8))).Estado;
                encontrado = false;
            }
            catch (Exception)
            {

            }
            string msg = "Se va a convertir una "+nw+" a "+org;
            if (estado == "0")
            {
                msg = msg + ". Esta conversion no ha sido compatible en casos anteriores, si desea continuar sera bajo su propio riesgo. ¿Desea continuar?";
            }
            else if (estado == "1")
            {
                msg = msg + ". Esta conversion es compatible. ¿Desea continua?";
            }
            else
            {
                msg = msg + ". No se tienen registros sobre esta conversión. ¿Desea continuar?";
            }
            if (msg_sino(msg))
            {
                if (encontrado)
                {
                    Guardar_caso();
                }
                if (_conversion.ConvertirModulo(_conversion))
                {
                    MessageBox.Show("Conversión realizada con éxito", "Terminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Guardar_caso()
        {
            try
            {
                _caso.Original = _conversion.Numoriginal.Substring(0, 8);
                _caso.Nuevo = _conversion.Numnuevo.Substring(0, 8);
                _caso.Estado = "2";
                _casos.Add(_caso);
            }
            catch (Exception)
            {
                MessageBox.Show("Error de lectura, uno o más archivos de configuración no se encuentran, reinstale el programa o contacte al soporte técnico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcerca_Click(object sender, EventArgs e)
        {
            FrmAcerca form = new FrmAcerca();
            form.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult uno = MessageBox.Show("¿Seguro que desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (uno == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private bool msg_sino(string msg)
        {
            bool res = false;
            DialogResult uno = MessageBox.Show(msg, "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (uno == DialogResult.Yes)
            {
                res = true;
            }
            return res;
        }

        private void wbPrincipal_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            try
            {
                var frame2 = wbPrincipal.Document.Window.Frames["J2534Result"];
                wbVista.DocumentText = ModificarHtml(frame2.Document.Body.InnerHtml);
            }
            catch (Exception)
            {
                MessageBox.Show("Debe revisar su conexión a internet", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                bool x = false;
                foreach (var item in _casos)
                {
                    _caso.Actualizar(item.Nuevo + "," + item.Original + "," + item.Estado, x);
                    x = true;
                }
            }
            catch (Exception)
            {

            }
            Application.Exit();
        }

        private void txtVin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtVin.Text.Length == 17)
            {
                if (e.KeyChar == (char)(Keys.Enter))
                {
                    BuscarParte(txtVin, "enteredVIN");
                }
            }
        }

        private void btnVin_Click(object sender, EventArgs e)
        {
            if (txtVin.Text.Length == 17)
            {
                BuscarParte(txtVin, "enteredVIN");
            }
        }

        private void BuscarParte(TextBox tx, string obj)
        {
            try
            {
                var frame = wbPrincipal.Document.Window.Frames["J2534Criteria"];
                var txt = frame.Document.GetElementById(obj);
                txt.SetAttribute("value", tx.Text.ToString());
                if (obj == "enteredVIN")
                {
                    txt.Focus();
                }
                var button = frame.Document.GetElementById("Submit");
                button.InvokeMember("click");
                wbVista.Visible = true;
                tx.Text = "";
                panel3.BackColor = Color.LightGray;
                panel4.BackColor = Color.LightYellow;
            }
            catch (Exception)
            {
                MessageBox.Show("El sistema no fue capaz de conectarse a internet, revise su conexión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtParte_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtParte.Text != "")
            {
                if (e.KeyChar == (char)(Keys.Enter))
                {
                    BuscarParte(txtParte, "enteredPartNumber");
                }
            }
        }

        private void btnPart_Click(object sender, EventArgs e)
        {
            if (txtParte.Text != "")
            {
                BuscarParte(txtParte, "enteredPartNumber");
            }            
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            if (_fespecial)
            {
                this.Size = new Size(390, 550);
                btnMore.Text = ">";
                _fespecial = false;
                panel3.BackColor = Color.Transparent;
                panel4.BackColor = Color.Transparent;
                wbVista.Visible = false;
                panel3.Visible = false;
            }
            else
            {
                this.Size = new Size(890, 550);
                btnMore.Text = "<";
                _fespecial = true;
                panel3.Visible = true;
            }
        }

        private string ModificarHtml(string codigo)
        {
            int indxInicial = codigo.IndexOf("<TABLE ");
            int indxFinal = codigo.IndexOf("</TABLE>");
            try
            {
                codigo = codigo.Substring(indxInicial, indxFinal - indxInicial) + "</TABLE>";
            }
            catch (Exception)
            { }
            return codigo;
        }

        private void configuracionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void rutaDeCalibracionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRuta form = new FrmRuta();
            form.ShowDialog();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
