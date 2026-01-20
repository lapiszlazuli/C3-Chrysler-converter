using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace C3Converter
{
    public class ClsEmail
    {
        MailMessage mail;
        SmtpClient SmtpServer;

        public ClsEmail()
        {
            MailMessage mail = new MailMessage();
            SmtpServer = new SmtpClient();
        }

        public void credenciales(string correo, string contra, int puerto, string host, bool ssl)
        {
            SmtpServer.Credentials = new System.Net.NetworkCredential(correo, contra);
            SmtpServer.Port = puerto;
            SmtpServer.Host = host;
            SmtpServer.EnableSsl = ssl;
        }

        public bool EnvarMail(string correo, string nombre, string sujeto, string cuerpo)
        {
            mail = new MailMessage();
            try
            {
                mail.From = new MailAddress("c3@computadorasdiaz.com.mx", nombre, Encoding.UTF8);
                mail.To.Add(correo);
                mail.Subject = sujeto;
                mail.Body = cuerpo;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
                SmtpServer.Send(mail);
                mail.Dispose();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
