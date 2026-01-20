using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3Converter
{
    public class ClsCodigo
    {       

        #region Constructores
        public ClsCodigo(ClsHardware h)
        {
            _hardware = h;
            Codigo = "";
            Codigoplanp = "";
        }
        #endregion

        #region Propiedades del objeto
        private string _codigo;
        private string _codigoplano;
        private ClsHardware _hardware;

        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = Codificacion(_hardware); }
        }

        public string Codigoplanp
        {
            get { return _codigoplano; }
            set { _codigoplano = Plano(_hardware); }
        }


        #endregion

        #region Métodos
        private string Codificacion(ClsHardware h)
        {
            string codigo = null;
            string c1 = "" + h.SerieOs.Substring(0, 1) + h.Processor.Substring(0, 1) + h.Pmemory.Substring(4, 1) + h.Baseboard.Substring(0, 1) + h.Bios.Substring(4, 1);
            string c2 = "" + h.SerieOs.Substring(1, 1) + h.Processor.Substring(0, 1) + h.Pmemory.Substring(3, 1) + h.Baseboard.Substring(1, 1) + h.Bios.Substring(3, 1);
            string c3 = "" + h.SerieOs.Substring(2, 1) + h.Processor.Substring(0, 1) + h.Pmemory.Substring(2, 1) + h.Baseboard.Substring(2, 1) + h.Bios.Substring(2, 1);
            string c4 = "" + h.SerieOs.Substring(3, 1) + h.Processor.Substring(0, 1) + h.Pmemory.Substring(1, 1) + h.Baseboard.Substring(3, 1) + h.Bios.Substring(1, 1);
            string c5 = "" + h.SerieOs.Substring(4, 1) + h.Processor.Substring(0, 1) + h.Pmemory.Substring(0, 1) + h.Baseboard.Substring(4, 1) + h.Bios.Substring(0, 1);
            codigo = c1 + c2 + c3 + c4 + c5;
            return codigo;
        }

        private string Plano(ClsHardware h)
        {
            string codigo = null;
            string c1 = h.SerieOs.Substring(0, 5);
            string c2 = h.Processor.Substring(0, 1);
            string c3 = h.Pmemory.Substring(0, 5);
            string c4 = h.Baseboard.Substring(0, 5);
            string c5 = h.Bios.Substring(0, 5);
            codigo = c1 + " " + c2 + " " + c3 + " " + c4 + " " + c5;
            return codigo;
        }
        #endregion
    }
}
