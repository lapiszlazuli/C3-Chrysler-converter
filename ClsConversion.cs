using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Converter
{
    public class ClsConversion
    {
        #region Constructores 
        public ClsConversion()
        {
            Rutafija = "";
        }
        #endregion

        #region Propiedades del objeto
        private string _numoriginal;
        private string _numnuevo;
        private string _ruta;
        private string _aflpart;
        private string _aflbin;
        private string _afms;
        private string _rutafija;

        public string Numoriginal
        {
            get { return _numoriginal; }
            set { _numoriginal = value; }
        }

        public string Numnuevo
        {
            get { return _numnuevo; }
            set { _numnuevo = value; }
        }

        public string Ruta
        {
            get { return _ruta; }
            set { _ruta = value; }
        }

        public string Aflpart
        {
            get { return _aflpart; }
            set { _aflpart = value; }
        }

        public string Aflbin
        {
            get { return _aflbin; }
            set { _aflbin = value; }
        }

        public string Afms
        {
            get { return _afms; }
            set { _afms = value; }
        }

        public string Rutafija
        {
            get { return _rutafija; }
            set { _rutafija = Environment.CurrentDirectory.Substring(0, 1) + ":\\Users\\" + Environment.UserName + "\\AppData\\Local\\Temp\\Low"; }
        }

        #endregion

        #region Métodos
        public bool ConvertirModulo(ClsConversion c)
        {
            bool ban = false;
            if (LimpiarLow(c.Rutafija))
            {
                if (CopiarArchivos(c))
                {
                    try
                    {
                        string xx = null;
                        string line = "";
                        string[] dirs = Directory.GetFiles(@"" + c.Rutafija, "*.flpart");
                        StreamReader file = new StreamReader(dirs[0].ToString());
                        while ((xx = file.ReadLine()) != null)
                        {
                            line = line + xx;
                        }
                        file.Close();
                        int j = 0;
                        string line2 = line;
                        if (line.Contains("</FlPart>"))
                        {
                            j = line.IndexOf("</FlPart>", 0);
                            line2 = line2.Replace("</FlPart>", "<OldPartInfo><OldPart>" + c.Numnuevo + "</OldPart><Generic>0</Generic></OldPartInfo></FlPart>");
                        }
                        if (line.Contains("</ModuleId>"))
                        {
                            int indx = line.IndexOf("</ModuleId>", 0);
                            string fms = line.Substring((indx - 3), 3);
                            DirectoryInfo di = new DirectoryInfo(c.Ruta);
                            try
                            {
                                foreach (var it in di.GetFiles("*" + fms + ".fms"))
                                {
                                    c.Afms = it.FullName;
                                }
                                System.IO.File.Copy(c.Afms, Path.Combine(c.Rutafija, Path.GetFileName(c.Afms)), true);
                            }
                            catch (Exception)
                            {
                                //throw;
                            }
                        }
                        FrmCarga x = new FrmCarga();
                        x.ShowDialog();
                        System.IO.File.WriteAllText(dirs[0].ToString(), line2);
                        try
                        {
                            System.Diagnostics.Process.Start(@"C:\Program Files\J2534\J2534 Application\launchLegacyApp.vbs");
                        }
                        catch (Exception)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(@"C:\Program Files (x86)\J2534\J2534 Application\launchLegacyApp.vbs");
                            }
                            catch (Exception)
                            {
                                MessageBox.Show("Ya puede abrir su servidor J2534", "Informmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        ban = true;
                    }
                    catch(Exception)
                    {
                        ban = false;
                    }
                }
            }
            return ban;
        }

        private bool LimpiarLow(string r)
        {
            string[] fileDest;
            try
            {
                fileDest = Directory.GetFiles(r);
                foreach (string filePath in fileDest)
                {
                    File.Delete(filePath);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool CopiarArchivos(ClsConversion c)
        {
            //string fileName, destFile;
            if (System.IO.Directory.Exists(c.Ruta))
            {
                try
                {
                    System.IO.File.Copy(c.Aflpart, Path.Combine(c.Rutafija, Path.GetFileName(c.Aflpart)), true);
                    System.IO.File.Copy(c.Aflbin, Path.Combine(c.Rutafija, Path.GetFileName(c.Aflbin)), true);
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
                /*
                string[] files = System.IO.Directory.GetFiles(c.Ruta);
                foreach (string s in files)
                {
                    fileName = System.IO.Path.GetFileName(s);
                    destFile = System.IO.Path.Combine(c.Rutafija, fileName);
                    System.IO.File.Copy(s, destFile, true);
                }
                */
            }
            else
            {
                return false;
            }
        }
        #endregion
    }
}
