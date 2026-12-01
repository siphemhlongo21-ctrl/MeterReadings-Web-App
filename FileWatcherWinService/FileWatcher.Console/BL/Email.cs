using FileWatcherWinService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FileWatcher.Console.BL
{
    public class Email
    {
        private MeterReadingNotificationEntities db = new MeterReadingNotificationEntities();
        private CesarDbContext core = new CesarDbContext();

        public void GenerateEmail(string recipientName, string recipientEmail, string subject, string body, string referenceId)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", recipientName);
                    emailBody = emailBody.Replace("#BODYTEXT#", body);


                    var email = new EmailQueueItem
                    {
                        ApplicationId = 1,
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = 5,
                        ToList = "lebohang.motloung@durban.gov.za",
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = referenceId,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<string> ExtractEmails(string text)
        {
            List<string> emailList = new List<string>();
            const string MatchEmailPattern =
           @"(([\w-]+\.)+[\w-]+|([a-zA-Z]{1}|[\w-]{2,}))@"
           + @"((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\."
             + @"([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|"
           + @"([a-zA-Z]+[\w-]+\.)+[a-zA-Z]{2,4})";
            Regex rx = new Regex(MatchEmailPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection matches = rx.Matches(text);
            // Report the number of matches found.
            int noOfMatches = matches.Count;
            // Report on each match.

            foreach (Match match in matches)
            {
                emailList.Add(match.Value.ToString());
            }
            return emailList;
        }
    }
}
