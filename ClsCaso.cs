using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3Converter
{
    public class ClsCaso
    {
        #region Constructores
        public ClsCaso()
        {

        }

        public ClsCaso(string o, string n, string e)
        {
            Original = o;
            Nuevo = n;
            Estado = e;
        }
        #endregion

        #region Propiedades del objeto
        private string _original;
        private string _nuevo;
        private string _estado;
        private ClsCaso _caso;
        private List<ClsCaso> _casos;

        public string Original
        {
            get { return _original; }
            set { _original = value; }
        }

        public string Nuevo
        {
            get { return _nuevo; }
            set { _nuevo = value; }
        }

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }
        #endregion

        #region Métodos
        public List<ClsCaso> LeerCasos()
        {
            _casos = new List<ClsCaso>();
            try
            {
                using (StreamReader sr = new StreamReader(Environment.CurrentDirectory + "\\c3cf.c3"))
                {
                    string linea = sr.ReadLine();
                    do
                    {
                        string[] prob = linea.Split(',');
                        _caso = new ClsCaso(prob[0], prob[1], prob[2]);
                        _casos.Add(_caso);
                    } while ((linea = sr.ReadLine()) != null);
                    sr.Close();
                }                    
            }
            catch (Exception)
            {
                _casos.Clear();
            }
            return _casos;
        }

        public bool Crear()
        {
            bool status = false;
            string ruta = Environment.CurrentDirectory + "\\c3cf.c3";
            try
            {
                File.Delete(ruta);
                StreamWriter swr = new StreamWriter(ruta, false);
                swr.WriteLine("12345678,87654321,0");
                swr.Close();
                status = true;
            }
            catch (Exception)
            {
                status = false;
            }
            return status;
        }

        public void Actualizar(string linea, bool estatus)
        {
            try
            {
                StreamWriter swr = new StreamWriter(Environment.CurrentDirectory + "\\c3cf.c3", estatus);
                swr.WriteLine(linea);
                swr.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
