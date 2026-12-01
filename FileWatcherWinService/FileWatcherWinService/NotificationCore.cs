using FileWatcherWinService.BL;
using FileWatcherWinService.Models;
using Microsoft.SharePoint.Administration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FileWatcherWinService
{
    public static class NotificationCore
    {
        private static readonly string _unProcessedDirectory = ConfigurationManager.AppSettings["WatchPath1"];
        public static void ProcessReadings()
        {
            string proccessed = ConfigurationManager.AppSettings["FileDirectoryProccessed"];
            try
            {
                var list = Directory.GetFiles(_unProcessedDirectory, "*");
                if (list.Length == 0)//Log Exception
                    return;
                foreach (var file in list)
                {
                    try
                    {
                        FileInfo fi = new FileInfo(file);
                        var timestamp = DateTime.Now.ToFileTime();
                        string extn = fi.Extension;
                        string nfname = timestamp + extn;

                        if (File.ReadLines(file).ToList().Count == 0)
                        {
                            File.Move(file, @proccessed + nfname);
                            continue;
                        }
                        string fnwex = Path.GetFileNameWithoutExtension(file);
                        string[] fiList = fnwex.Split('_');


                        string backupDirectory = ConfigurationManager.AppSettings["LogFiles"];

                        var timestampz0 = DateTime.Now.ToString("dd-mm-yyyyHHmmss");

                        string[] lines = File.ReadAllLines(file);

                        List<string> listOfObjects = new List<string>();
                        listOfObjects.Clear();
                        listOfObjects = System.IO.File.ReadLines(file).ToList();

                        using (StreamWriter writetext = new StreamWriter(@backupDirectory + fiList[0] + "_Start_Logs_" + timestampz0 + ".txt"))
                        {
                            writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + UnixTimeToDateTime(1553225573655));
                            writetext.WriteLine("====FILE===\n\r");
                            writetext.WriteLine(file);
                            for (int i = 0; i < listOfObjects.Count; i++)
                            {
                                writetext.WriteLine(listOfObjects[i]);
                            }

                        }
                        List<String> enl = new List<string>();

                        var linesLst = File.ReadLines(file).ToList();
                        var items = new List<string>();
                        Boolean checkFileFormat = false;

                        foreach (var i in linesLst)
                        {
                            String[] columns = i.Split(null);
                            checkFileFormat = true;
                            var cleanColumns = columns.Where(c => c.Length > 1 && !c.Contains("DIAL")).ToList();


                            if (cleanColumns.Count == 0)
                                continue;

                            string status,
                                ReadingType,
                                SubmittedDate,
                                IDNumber,
                                AccountNo,
                                MeterNo,
                                PodNo,
                                Reading,
                                RMSStatus;
                            if (cleanColumns.Count == 10)
                            {
                                status = cleanColumns[6].Trim();
                                ReadingType = cleanColumns[3].Trim();
                                SubmittedDate = cleanColumns[4].Trim();
                                IDNumber = cleanColumns[9].Trim();
                                AccountNo = cleanColumns[0].Trim();
                                MeterNo = cleanColumns[2].Trim();
                                PodNo = cleanColumns[1].Trim();
                                Reading = cleanColumns[5].Trim();
                                RMSStatus = cleanColumns[8].Trim();
                            }
                            else
                            {
                                status = cleanColumns[7].Trim();
                                ReadingType = cleanColumns[4].Trim();
                                SubmittedDate = cleanColumns[5].Trim();
                                IDNumber = cleanColumns[10].Trim();
                                AccountNo = cleanColumns[0].Trim();
                                MeterNo = cleanColumns[2].Trim();
                                PodNo = cleanColumns[1].Trim();
                                Reading = cleanColumns[6].Trim();
                                RMSStatus = cleanColumns[9].Trim();
                            }

                            eServicesEntities eservice = new eServicesEntities();
                            Account account = eservice.Accounts.FirstOrDefault(x => x.AccountNumber == AccountNo);
                            Email mail = new Email();

                            string recipientName = null,
                                    recipientEmail = null,
                                    subject = null,
                                    body = null,
                                    referenceId = null;
                            string newReadingType = ReadingType == "ELRC" ? "electricity" : "water";
                            referenceId = AccountNo;

                            if ((RMSStatus == "Accepted") || (RMSStatus == "Rejected"))
                            {
                                updateRmsstutus(RMSStatus, ReadingType, SubmittedDate, IDNumber, AccountNo, MeterNo, PodNo, Reading);

                                if (account != null)
                                {

                                    //recipientEmail = CustomerDetails.EmailAddress;
                                    if (RMSStatus == "Accepted")
                                    {
                                        recipientName = "Sir/Madam";

                                        subject = $"Meter Reading Review- [{AccountNo}]";

                                        body = $"Please be advised that your {newReadingType} meter reading has been submitted for processing. Please note that your reading shall not be used for billing if a reading recorded by an official meter reader is available for billing." +
                                            $"<br/ ><br/ >Submitted Reading: {Reading} <br/ >Read Date: {SubmittedDate}";
                                    }
                                    else if (RMSStatus == "Rejected")
                                    {
                                        recipientName = "Sir/Madam";

                                        subject = $"Meter Reading Review- [{AccountNo}]";

                                        body = $"Please be advised that your {newReadingType} meter reading has NOT been submitted for processing as it is subject to further review. We sincerely apologise for any inconvenience." +
                                            $"<br/ ><br/ >Submitted Reading: {Reading} <br/ >Read Date: {SubmittedDate}";
                                    }
                                    SendNotifications(AccountNo, referenceId, recipientName, body, subject);
                                }
                                Console.WriteLine($"Notification successfully sent for account number: {AccountNo}. Reading date received: {SubmittedDate}");
                            }
                            else
                            {
                                updateRmsstutus("Received", ReadingType, SubmittedDate, IDNumber, AccountNo, MeterNo, PodNo, Reading);
                                if (account != null)
                                {
                                    recipientName = "Sir/Madam";
                                    //recipientEmail = CustomerDetails.EmailAddress;
                                    subject = $"Meter Reading Received- [{AccountNo}]";

                                    body = $"Thank you for submitting your {newReadingType} reading. Please note that your reading may not be used for billing if a reading recorded by an official meter reader is available for billing." +
                                        $"<br/ ><br/ >Submitted Reading: {Reading} <br/ >Read Date: {SubmittedDate}";

                                    SendNotifications(AccountNo, referenceId, recipientName, body, subject);
                                }
                            }
                        }
                        if (checkFileFormat == true)
                        {
                            File.Move(file, @proccessed + nfname);
                            using (StreamWriter writetext = new StreamWriter(@backupDirectory + fiList[0] + "_Logs_" + timestampz0 + ".txt"))
                            {
                                writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + UnixTimeToDateTime(1553225573655));
                            }
                            //Then write code for log detail of file in text file.
                            CreateTextFile(_unProcessedDirectory, fi.Name);
                        }
                        else
                        {
                            string myErrorDirectory = ConfigurationManager.AppSettings["ErrorLogDirectory"];
                            using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + timestampz0 + ".txt"))
                            {
                                writetext.WriteLine("Error: " + "file Format is not the same as Original Format");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string myErrorDirectory = ConfigurationManager.AppSettings["ErrorLogDirectory"];
                        using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + DateTime.Now.Ticks + ".txt"))
                        {
                            writetext.WriteLine($"Error: {ex.ToString()}");
                        }
                    }   
                }
            }
            catch (Exception ex)
            {
                string myErrorDirectory = ConfigurationManager.AppSettings["ErrorLogDirectory"];
                using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + DateTime.Now.Ticks + ".txt"))
                {
                    writetext.WriteLine($"Error: {ex.ToString()}");
                }
            }
        }

        /// <summary>
        /// Sends notiication to all linked email addresses. 
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="referenceId"></param>
        /// <param name="recipientName"></param>
        /// <param name="body"></param>
        /// <param name="subject"></param>
        private static void SendNotifications(string accountNumber, string referenceId, string recipientName, string body, string subject)
        {
            using (eServicesEntities eServicesEntities = new eServicesEntities())
            {

                //Notify all linked emails.
                List<LinkedEmail> linkedEmails = eServicesEntities.LinkedEmails.Include(l => l.LinkedAccount)
                                                                      .Include(l => l.LinkedAccount.Account)
                                                                      .Where(l => l.LinkedAccount.Account.AccountNumber == accountNumber && l.IsActive && !l.IsDeleted).ToList();
                foreach (LinkedEmail linkedEmail in linkedEmails)
                {
                    if (!string.IsNullOrEmpty(linkedEmail.EmailAddress))
                        new Email().GenerateEmail(recipientName, linkedEmail.EmailAddress, subject, body, referenceId);
                }
            }

        }
        public static DateTime UnixTimeToDateTime(long unixtime)
        {
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixtime).ToLocalTime();
            return dtDateTime;
        }
        public static void CreateTextFile(string FullPath, string FileName)
        {
            StreamWriter SW;
            if (!File.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "txtStatus_" + DateTime.Now.ToString("yyyyMMdd") + ".txt")))
            {
                SW = File.CreateText(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "txtStatus_" + DateTime.Now.ToString("yyyyMMdd") + ".txt"));
                SW.Close();
            }
            using (SW = File.AppendText(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "txtStatus_" + DateTime.Now.ToString("yyyyMMdd") + ".txt")))
            {
                SW.WriteLine("File Created with Name: " + FileName + " at this location: " + FullPath);
                SW.Close();
            }
        }
        private static void updateRmsstutus(string status, string ReadingType, string SubmittedDate, string IDNumber, string AccountNo, string MeterNo, string PodNo, string Reading)
        {
            try
            {
                using (MeterReadingsDBEntities mr = new MeterReadingsDBEntities())
                {
                    if (ReadingType == "ELRC")
                    {
                        ReadingType = "Electricity";
                    }

                    var submittedDate = Convert.ToDateTime(SubmittedDate);
                    if (ReadingType == "Electricity")
                    {
                        ElectricityReading al = new ElectricityReading();

                        UpdateRMSStatus UR = new UpdateRMSStatus();

                        var reading = mr.ElectricityReadings.FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == DbFunctions.TruncateTime(submittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));

                        if (reading != null)
                        {
                            reading.RMSDecision = status;
                            mr.ElectricityReadings.AddOrUpdate(reading);
                            mr.SaveChanges();
                        }

                    }
                    else if (ReadingType == "WATER")
                    {
                        WaterReading al = new WaterReading();

                        UpdateRMSStatus UR = new UpdateRMSStatus();
                        var reading = mr.WaterReadings.FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == DbFunctions.TruncateTime(submittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));

                        if (reading != null)
                        {
                            reading.RMSDecision = status;
                            mr.WaterReadings.AddOrUpdate(reading);
                            mr.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string myErrorDirectory = ConfigurationManager.AppSettings["ErrorLogDirectory"];
                using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + DateTime.Now.Ticks + ".txt"))
                {
                    writetext.WriteLine($"Error: {ex.ToString()}");
                }
            }
        
        }

    }
}
