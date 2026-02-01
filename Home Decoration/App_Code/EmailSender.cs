using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Mail;

namespace Home_Decoration.App_Code
{
    public class EmailSender
    {
        string myemail = "khushikasaudhankasaudhan@gmail.com";
        string mailpass = "zyapyvwydnxuadaq";
        public bool SendMyEmail(string SendTo,string Subject,string Message)
        {
            try
            {
                //setting my email message
                MailAddress fromemail = new MailAddress(myemail, "Home_Decoration");
                MailMessage msg = new MailMessage();
                msg.To.Add(SendTo);
                msg.From = fromemail;
                msg.Subject = Subject;
                msg.Body = Message;
                msg.Sender = fromemail;
                //setting my credentials and protocols...
                SmtpClient Client = new SmtpClient();
                NetworkCredential nc = new NetworkCredential(myemail, mailpass);
                Client.UseDefaultCredentials = false;
                Client.Credentials = nc;
                Client.Port = 587;
                Client.Host = "smtp.gmail.com";
                Client.EnableSsl = true;
                Client.Send(msg);
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }
        public int GenerateOTP()
        {
            Random r = new Random();
            int code = r.Next(1000, 9999);
            return code;
        }
    }
}