using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;


namespace MeterReadings.Models

{
    public class Email
    {
        public string StatusCode { get; set; }
        public string StatusMessage { get; set; }

    }
    public  class MessageServices 
    {
        public  static Email SendEmail(string subject, string body, string to, string fromdisplayname, string fromemail)
        {
            Email Email = new Email();
            Email.StatusCode = "1";
            Email.StatusMessage = "Success";
            try
            {
                //body = "";

                MailMessage msg = new MailMessage();
                if(String.IsNullOrEmpty(fromemail))
                {
                     fromemail = ConfigurationManager.AppSettings["Fromemail"].ToString();
                }
                if (String.IsNullOrEmpty(to))
                {
                    to = ConfigurationManager.AppSettings["ToEmail"].ToString();
                }
                msg.From = new MailAddress(fromemail, fromdisplayname);

                msg.To.Add(to);
                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient();

                int Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["Timeout"].ToString());
                string Host = ConfigurationManager.AppSettings["Host"].ToString();

                smtp.Timeout = Timeout;
                smtp.Host = Host;

                string SendEmail = ConfigurationManager.AppSettings["SendEmail"].ToString();
                string UserName = ConfigurationManager.AppSettings["UserName"].ToString();
                string Password = ConfigurationManager.AppSettings["Password"].ToString();
                bool UseDefaultCredentials = Convert.ToBoolean(ConfigurationManager.AppSettings["UseDefaultCredentials"].ToString());
                int Port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"].ToString());
                bool EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"].ToString());


                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                smtp.UseDefaultCredentials = UseDefaultCredentials;
                NetworkCred.UserName = UserName;
                NetworkCred.Password = Password;
                //smtp.Credentials=new NetworkCredential(UserName, Password);
                smtp.Credentials = NetworkCred;
                smtp.Port = Port;
                smtp.EnableSsl = EnableSsl;

                smtp.EnableSsl = false;

                //System.Net.Mail.Attachment attachment;
                //attachment = new System.Net.Mail.Attachment(filepath);
                //msg.Attachments.Add(attachment);

                if (SendEmail == "true")
                {
                    try
                    {
                        smtp.Send(msg);

                        Email.StatusCode = "1";
                        Email.StatusMessage = "Success";
                    }
                    catch (SmtpFailedRecipientException ex)
                    {
                        SmtpStatusCode statusCode = ex.StatusCode;
                        Email.StatusCode = "0";
                        Email.StatusMessage = "Error with SMTP connection\n" + ex.Message;
                    }

                    finally
                    {
                        msg.Dispose();
                    }
                }

            }
            catch (Exception ex)
            {
                Email.StatusCode = "0";
                Email.StatusMessage = "Error configuring smtp settings\n" + ex.Message;
                var eee = ex.Message;
            }

            return Email;
        }
        public async Task< Email> SendEmailAsync(string subject, string body, string to, string fromdisplayname, string fromemail)
        {
            Email Email = new Email();
            Email.StatusCode = "1";
            Email.StatusMessage = "Success";
            try
            {
                //body = "";

                MailMessage msg = new MailMessage();
                if (String.IsNullOrEmpty(fromemail))
                {
                    fromemail = ConfigurationManager.AppSettings["Fromemail"].ToString();
                }
                msg.From = new MailAddress(fromemail, fromdisplayname);

                msg.To.Add(to);
                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient();

                int Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["Timeout"].ToString());
                string Host = ConfigurationManager.AppSettings["Host"].ToString();

                smtp.Timeout = Timeout;
                smtp.Host = Host;

                string SendEmail = ConfigurationManager.AppSettings["SendEmail"].ToString();
                string UserName = ConfigurationManager.AppSettings["UserName"].ToString();
                string Password = ConfigurationManager.AppSettings["Password"].ToString();
                bool UseDefaultCredentials = Convert.ToBoolean(ConfigurationManager.AppSettings["UseDefaultCredentials"].ToString());
                int Port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"].ToString());
                bool EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"].ToString());


                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                smtp.UseDefaultCredentials = UseDefaultCredentials;
                NetworkCred.UserName = UserName;
                NetworkCred.Password = Password;
                //smtp.Credentials=new NetworkCredential(UserName, Password);
                smtp.Credentials = NetworkCred;
                smtp.Port = Port;
                smtp.EnableSsl = EnableSsl;

                smtp.EnableSsl = false;

                //System.Net.Mail.Attachment attachment;
                //attachment = new System.Net.Mail.Attachment(filepath);
                //msg.Attachments.Add(attachment);

                if (SendEmail == "true")
                {
                    try
                    {
                       await smtp.SendMailAsync(msg);

                        Email.StatusCode = "1";
                        Email.StatusMessage = "Success";
                    }
                    catch (SmtpFailedRecipientException ex)
                    {
                        SmtpStatusCode statusCode = ex.StatusCode;
                        Email.StatusCode = "0";
                        Email.StatusMessage = "Error with SMTP connection\n" + ex.Message;
                    }

                    finally
                    {
                        msg.Dispose();
                    }
                }

            }
            catch (Exception ex)
            {
                Email.StatusCode = "0";
                Email.StatusMessage = "Error configuring smtp settings\n" + ex.Message;
                var eee = ex.Message;
            }

            return Email;
        }
    }
}
