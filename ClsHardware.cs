using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace C3Converter
{
    public class ClsHardware
    {

        #region Constructores
        public ClsHardware()
        {
            SerieOs = "";
            Processor = "";
            Pmemory = "";
            Baseboard = "";
            Bios = "";
        }
        #endregion

        #region Propiedades del objeto
        private string _serieos;
        private string _processor;
        private string _pmemory;
        private string _baseboard;
        private string _bios;

        public string SerieOs
        {
            get { return _serieos; }
            set { _serieos = Request("SELECT * FROM Win32_OperatingSystem", "SerialNumber", "1A2B3", 5); }
        }

        public string Processor
        {
            get { return _processor; }
            set { _processor = Request("SELECT * FROM Win32_Processor", "SocketDesignation", "C4D5E", 1); }
        }

        public string Pmemory
        {
            get { return _pmemory; }
            set { _pmemory = Request("SELECT * FROM Win32_PhysicalMemory", "PartNumber", "6F7G8", 5); }
        }

        public string Baseboard
        {
            get { return _baseboard; }
            set { _baseboard = Request("SELECT * FROM Win32_BaseBoard", "SerialNumber", "H9I10", 5); }
        }

        public string Bios
        {
            get { return _bios; }
            set { _bios = Request("SELECT * FROM Win32_BIOS", "SerialNumber", "J11K1", 5); }
        }
        #endregion

        #region Métodos
        private string Request(string x, string y, string dflt, int lim)
        {
            string value = null;
            try
            {
                ManagementObjectSearcher mos = new ManagementObjectSearcher("\\root\\CIMV2", x);
                foreach (var item in mos.Get())
                {
                    value = item[y].ToString();
                }
                if (value.Length < lim || (value == "" && value == " "))
                {
                    value = dflt;
                }
            }
            catch (Exception)
            {
                value = dflt;
            }
            return value;
        }
        #endregion

    }
}
