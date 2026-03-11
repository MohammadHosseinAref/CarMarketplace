using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace PrgCar.Services
{
    public class ConfirmEmail
    {
        public static void  sendEmail(string emailUser, string subject, String body)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("marketmvc528@gmail.com");

            mail.To.Add(emailUser);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);

            client.EnableSsl = true;
            client.Credentials = new System.Net.NetworkCredential("marketmvc528@gmail.com", "09364412060");

            client.Send(mail);

        }
    }
}
