using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3Converter
{
    public class ClsDocumento
    {
        #region Constructores
        public ClsDocumento(string ruta)
        {
            RutaDoc = ruta + "\\Documento_calibraciones.xlsx";
            //RutaDoc = "C:\\Users\\Manuel\\Downloads\\computadoras dodge.xlsx";
        }
        #endregion

        #region Propiedades
        private string _rutadoc;

        public string RutaDoc
        {
            get { return _rutadoc; }
            set { _rutadoc = value; }
        }

        #endregion

        #region Métodos
        public string Info (string criterio)
        {
            string temp = null;
            try
            {
                using (var stream = File.Open(RutaDoc, FileMode.Open, FileAccess.Read))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet();
                        DataTable table = result.Tables[0];
                        DataRow[] rows = table.Select("CONVERT([Column2], System.String) LIKE '*" + criterio + "*' OR CONVERT([Column3], System.String) LIKE '*" + criterio + "*'");
                        DataRow roww = rows[0];
                        temp = roww.ItemArray[0].ToString();
                    }
                }
            }
            catch (Exception)
            {}
            return temp;
        }
        #endregion
    }
}
