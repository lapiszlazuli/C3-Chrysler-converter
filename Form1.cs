using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C3Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Ruta del fichero Excel
            string filePath = "C:\\Users\\Manuel\\Downloads\\computadoras dodge.xlsx";

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet();

                    // Ejemplos de acceso a datos
                    DataTable table = result.Tables[0];
                    DataRow row = table.Rows[1];
                    string cell = row[0].ToString();

                    //string add = "04606088";
                    DataRow[] rows = table.Select("[Column0] LIKE '*04606088*'");
                    DataRow roww = rows[0];
                    string temp = roww.ItemArray[0].ToString();

                }
            }
        }
    }
}
