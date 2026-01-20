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
    public partial class FrmNube : Form
    {
        private string pp = null, cc = null, ruta_c = null, ee =null;
        string[] archivos = new string[3];

        public FrmNube()
        {
            InitializeComponent();
        }

        private void FrmNube_Load(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            Recorrercarpetas(pp, cc, ee);
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Close();
        }

        private void FrmNube_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)(Keys.Escape))
            {
                backgroundWorker1.CancelAsync();
            }
        }

        public string ShowDialog(string p, string c, string e)
        {
            pp = p; cc = c; ee = e;
            ShowDialog();
            return ruta_c;
        }

        private void Recorrercarpetas(string p, string c, string e)
        {
            try
            {
                string[] forlders = Directory.GetDirectories(p);
                foreach (var item in forlders)
                {
                    string[] ruta = Directory.GetFiles(item, "*" + c + "*flpart");
                    if (ruta.Length != 0)
                    {
                        DirectoryInfo di = new DirectoryInfo(Path.GetDirectoryName(ruta[0]));
                        foreach (var it in di.GetFiles(c+"*.flpart"))
                        {
                            ruta_c = it.FullName;
                        }
                        //Directory.GetFiles();
                        ruta = new string[0];
                        return;
                    }
                }
                string[] carpetas = Directory.GetDirectories(p);
                foreach (var item in carpetas)
                {
                    Recorrercarpetas(item, c, e);
                }
            }
            catch (Exception) { }
        }
    }
}
