using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileWatcherWinService.Models;
using FileWatcherWinService.BL;
using System.Data.Entity;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Threading;

namespace FileWatcher.Console
{
    public class FileWatcher
    {
        public string WatchPath1 { get; set; }
        public string WatchPath2 { get; set; }
        public FileWatcher()
        {
            WatchPath1 = ConfigurationManager.AppSettings["WatchPath1"];
            WatchPath2 = ConfigurationManager.AppSettings["WatchPath2"];
        }


        public void fileWatcherWatchDdriveArticleimagefolder_Created(string fileName)
        {
            try
            {
                //Thread.Sleep(1000);
                //Then we need to check file is exist or not which is created.
                if (CheckFileExistance(WatchPath1, fileName))
                {
                    var fullPath = Path.Combine(WatchPath1, fileName);
                    FileInfo fi = new FileInfo(fullPath);
                    string fnwex = Path.GetFileNameWithoutExtension(fullPath);

                    string[] fiList = fnwex.Split('_');
                    var timestamp = DateTime.Now.ToFileTime();

                    string extn = fi.Extension;
                    string nfname = timestamp + extn;
                    string myDirectory = ConfigurationManager.AppSettings["LogFiles"];

                    var timestampz0 = DateTime.Now.ToString("dd-mm-yyyyHHmmss");

                    string[] lines = File.ReadAllLines(fullPath);

                    // Lis



                    List<string> listOfObjects = new List<string>();
                    listOfObjects.Clear();
                    listOfObjects = System.IO.File.ReadLines(fullPath).ToList();

                    using (StreamWriter writetext = new StreamWriter(@myDirectory + fiList[0] + "_Start_Logs_" + timestampz0 + ".txt"))
                    {
                        writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + UnixTimeToDateTime(1553225573655));
                        writetext.WriteLine("====FILE===\n\r");
                        writetext.WriteLine(fullPath);
                        for (int i = 0; i < listOfObjects.Count; i++)
                        {
                            writetext.WriteLine(listOfObjects[i]);
                        }

                    }

                    #region Method
                    //string fname = fi.Name;
                    //List<Sms> bSMSs = new List<Sms>();
                    //for (int j = 0; j < lines.Length; j++)
                    //{
                    //    string[] arr = lines[j].Split(',', '"');
                    //    string[] forNum = lines[j].Split(',');
                    //    string number = forNum[0];
                    //    int posIndex = lines[j].IndexOf(",");
                    //    string nuMsg = lines[j].Substring(posIndex + 1).TrimStart('"').TrimEnd('"');

                    //    string msisdn = number;
                    //    string msg = nuMsg;

                    //    if (msg.Length > 459)
                    //        msg = msg.Substring(0, 459);
                    //    msisdn = FormatMobileNo(msisdn);

                    //    Sms sms = new Sms();
                    //    sms.recipientNumber = msisdn;
                    //    sms.message = msg;
                    //    sms.campaign = fname;
                    //    bSMSs.Add(sms);
                    //    if (j % 7000 == 0)
                    //    {
                    //        sendBulkMessage(bSMSs);
                    //        bSMSs.Clear();
                    //    }


                    //}

                    //sendBulkMessage(bSMSs);
                    #endregion

                    List<String> enl = new List<string>();

                    var list = File.ReadLines(fullPath).ToList();
                    var items = new List<string>();
                    Boolean checkFileFormat = true;

                    //foreach (var i in list)
                    //{
                    //    //if (i.Length > 229)
                    //    if (i.Length <= 245)
                    //    {
                    //        checkFileFormat = true;

                    //        items.Add(i.Substring(0, 20));
                    //        items.Add(i.Substring(20, 20));
                    //        items.Add(i.Substring(40, 20));
                    //        items.Add(i.Substring(60, 10));
                    //        items.Add(i.Substring(70, 20));
                    //        items.Add(i.Substring(90, 11));
                    //        items.Add(i.Substring(101, 20));
                    //        items.Add(i.Substring(121, 22));
                    //        items.Add(i.Substring(143, 20));
                    //        items.Add(i.Substring(163, 20));
                    //        items.Add(i.Substring(183, 22));
                    //        items.Add(i.Substring(205, 21));
                    //        items.Add(i.Substring(226, i.Length - 226));

                    //        // string[] TextValues = (listOfObjects[i].ToString().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));

                    //        string status = (i.Substring(143, 20)).Trim(),
                    //            ReadingType = (i.Substring(70, 20)).Trim(),
                    //            SubmittedDate = (i.Substring(90, 11)).Trim(),
                    //            IDNumber = (i.Substring(226, i.Length - 226)).Trim(),
                    //            AccountNo = (i.Substring(0, 20)).Trim(),
                    //            MeterNo = (i.Substring(20, 20)).Trim(),
                    //            PodNo = (i.Substring(40, 20)).Trim(),
                    //            Reading = (i.Substring(121, 22)).Trim(),
                    //            RMSStatus = (i.Substring(205, 21)).Trim();

                    //        eServicesEntities eservice = new eServicesEntities();

                    //        // var CustomerDetails = eservice.CustomerDetails.ToList().LastOrDefault(x => (x.IdentificationNumber==IDNumber));

                    //        var CustomerDetails = eservice.CustomerDetails.FirstOrDefault(x => x.IdentificationNumber == IDNumber);
                    //        #region Method
                    //        if (CustomerDetails != null)
                    //        {
                    //            if (IDNumber != string.Empty)
                    //            {
                    //                string recipientName = null,
                    //                    recipientEmail = null,
                    //                    subject = null,
                    //                    body = null,
                    //                    referenceId = null;

                    //                if (CustomerDetails.EmailAddress != null)
                    //                {
                    //                    recipientEmail = CustomerDetails.EmailAddress;

                    //                }
                    //                else
                    //                {
                    //                    recipientEmail = null;
                    //                }

                    //                if ((RMSStatus == "Accepted") || (RMSStatus == "Rejected"))
                    //                {
                    //                    updateRmsstutus(RMSStatus, ReadingType, SubmittedDate, IDNumber, AccountNo, MeterNo, PodNo, Reading);

                    //                    string newReadingType = null;
                    //                    if (ReadingType == "ELRC")
                    //                    {
                    //                        newReadingType = "electricity";
                    //                    }
                    //                    else if (ReadingType == "WATER")
                    //                    {
                    //                        newReadingType = "water";
                    //                    }

                    //                    if (RMSStatus == "Accepted")
                    //                    {
                    //                        recipientName = "Sir/Madam,";


                    //                        //recipientEmail = CustomerDetails.EmailAddress ;

                    //                        subject = "Meter Reading Review";

                    //                        body = "Please be advised that your " + newReadingType + " meter reading has been submitted for processing. Please note that your reading shall not be used for billing if a reading recorded by an official meter reader is available for billing.";

                    //                        referenceId = "Customer Name";
                    //                    }
                    //                    else if (RMSStatus == "Rejected")
                    //                    {
                    //                        recipientName = "Sir/Madam,";

                    //                        subject = "Meter Reading Review";

                    //                        body = "Please be advised that your " + newReadingType + " meter reading has NOT been submitted for processing as it is subject to further review. We sincerely apologise for any inconvenience.";

                    //                        referenceId = "Customer Name";
                    //                    }

                    //                }
                    //                else
                    //                {
                    //                    string newReadingType = null;
                    //                    if (ReadingType == "ELRC")
                    //                    {
                    //                        newReadingType = "electricity";
                    //                    }
                    //                    else if (ReadingType == "WATER")
                    //                    {
                    //                        newReadingType = "Water";
                    //                    }


                    //                    recipientName = "Sir/Madam,";
                    //                    //recipientEmail = CustomerDetails.EmailAddress;
                    //                    subject = "Meter Reading Received";

                    //                    body = "Thank you for submitting your " + newReadingType + " reading. Please note that your reading may not be used for billing if a reading recorded by an official meter reader is available for billing.";
                    //                    referenceId = "Customer Name";

                    //                }
                    //                Email mail = new Email();

                    //                mail.GenerateEmail(recipientName, recipientEmail, subject, body, referenceId);

                    //                enl.Clear();
                    //            }
                    //            else
                    //            {
                    //                // enl.Add(listOfObjects[i]);

                    //                //enl.Add(listOfObjects[i]);
                    //                //createPDF(enl);
                    //                //enl.Clear();
                    //            }
                    //        }
                    //        #endregion

                    //    }
                    //    else
                    //    {
                    //        if (i.Length >= 249)
                    //        {
                    //            checkFileFormat = true;

                    //            items.Add(i.Substring(0, 20));
                    //            items.Add(i.Substring(20, 20));
                    //            items.Add(i.Substring(40, 20));
                    //            items.Add(i.Substring(60, 10));
                    //            items.Add(i.Substring(70, 20));
                    //            items.Add(i.Substring(90, 11));
                    //            items.Add(i.Substring(101, 20));
                    //            items.Add(i.Substring(121, 22));
                    //            items.Add(i.Substring(143, 20));
                    //            items.Add(i.Substring(163, 20));
                    //            items.Add(i.Substring(183, 22));
                    //            items.Add(i.Substring(205, 21));
                    //            items.Add(i.Substring(226, i.Length - 226));

                    //            // string[] TextValues = (listOfObjects[i].ToString().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));


                    //            string status = (i.Substring(143, 20)).Trim(),
                    //                ReadingType = (i.Substring(70, 20)).Trim(),
                    //                SubmittedDate = (i.Substring(90, 11)).Trim(),
                    //                IDNumber = ((i.Substring(243, i.Length - 243))).Trim(),
                    //                AccountNo = (i.Substring(0, 20)).Trim(),
                    //                MeterNo = (i.Substring(20, 20)).Trim(),
                    //                PodNo = (i.Substring(40, 20)).Trim(),
                    //                Reading = (i.Substring(121, 22)).Trim(),
                    //               RMSStatus = (i.Substring(216, 27)).Trim();

                    //            eServicesEntities eservice = new eServicesEntities();
                    //            //var CustomerDetails = eservice.CustomerDetails.ToList().LastOrDefault(x => (x.IdentificationNumber == IDNumber));

                    //            var CustomerDetails = eservice.CustomerDetails.FirstOrDefault(x => x.IdentificationNumber == IDNumber);
                    //            #region Method
                    //            if (CustomerDetails != null)
                    //            {
                    //                if (IDNumber != string.Empty)
                    //                {
                    //                    string recipientName = null,
                    //                        recipientEmail = null,
                    //                        subject = null,
                    //                        body = null,
                    //                        referenceId = null;

                    //                    if (CustomerDetails.EmailAddress != null)
                    //                    {
                    //                        recipientEmail = CustomerDetails.EmailAddress;
                    //                    }
                    //                    else
                    //                    {
                    //                        recipientEmail = null;
                    //                    }

                    //                    if ((RMSStatus == "Accepted") || (RMSStatus == "Rejected"))
                    //                    {
                    //                        updateRmsstutus(RMSStatus, ReadingType, SubmittedDate, IDNumber, AccountNo, MeterNo, PodNo, Reading);

                    //                        string newReadingType = null;
                    //                        if (ReadingType == "ELRC")
                    //                        {
                    //                            newReadingType = "electricity";
                    //                        }
                    //                        else if (ReadingType == "WATER")
                    //                        {
                    //                            newReadingType = "water";
                    //                        }

                    //                        if (RMSStatus == "Accepted")
                    //                        {
                    //                            recipientName = "Sir/Madam,";
                    //                            //recipientEmail = CustomerDetails.EmailAddress;

                    //                            subject = "Meter Reading Review";

                    //                            body = "Please be advised that your " + newReadingType + " meter reading has been submitted for processing. Please note that your reading shall not be used for billing if a reading recorded by an official meter reader is available for billing.";

                    //                            referenceId = "Customer Name";
                    //                        }
                    //                        else if (RMSStatus == "Rejected")
                    //                        {
                    //                            recipientName = "Sir/Madam,";
                    //                            //recipientEmail = "mnqobi.ntshangase@xetgroup.com";

                    //                            subject = "Meter Reading Review";

                    //                            body = "Please be advised that your " + newReadingType + " meter reading has NOT been submitted for processing as it is subject to further review. We sincerely apologise for any inconvenience.";

                    //                            referenceId = "Customer Name";
                    //                        }

                    //                    }
                    //                    else
                    //                    {
                    //                        string newReadingType = null;
                    //                        if (ReadingType == "ELRC")
                    //                        {
                    //                            newReadingType = "electricity";
                    //                        }
                    //                        else if (ReadingType == "WATER")
                    //                        {
                    //                            newReadingType = "Water";
                    //                        }


                    //                        recipientName = "Sir/Madam,";
                    //                        //recipientEmail = "mnqobi.ntshangase@xetgroup.com";
                    //                        subject = "Meter Reading Received";

                    //                        body = "Thank you for submitting your " + newReadingType + " reading. Please note that your reading may not be used for billing if a reading recorded by an official meter reader is available for billing.";
                    //                        referenceId = "Customer Name";

                    //                    }
                    //                    Email mail = new Email();

                    //                    mail.GenerateEmail(recipientName, recipientEmail, subject, body, referenceId);

                    //                    enl.Clear();
                    //                }
                    //                else
                    //                {
                    //                    // enl.Add(listOfObjects[i]);

                    //                    //enl.Add(listOfObjects[i]);
                    //                    //createPDF(enl);
                    //                    //enl.Clear();
                    //                }
                    //            }
                    //            #endregion
                    //        }
                    //    }


                    //}

                    if (checkFileFormat == true)
                    {
                        string proccessed = ConfigurationManager.AppSettings["FileDirectoryProccessed"];
                        System.IO.File.Move(fullPath, @proccessed + nfname);


                        using (StreamWriter writetext = new StreamWriter(@myDirectory + fiList[0] + "_Logs_" + timestampz0 + ".txt"))
                        {
                            writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + DateTime.Now.ToString());
                        }

                        //Then write code for log detail of file in text file.
                        //CreateTextFile(WatchPath1, e.Name);


                    }
                    else
                    {
                        string myErrorDirectory = ConfigurationManager.AppSettings["WatchPath2"];
                        //var timestampz0 = DateTime.Now.ToString("dd-mm-yyyyHHmmss");
                        using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + timestampz0 + ".txt"))
                        {
                            writetext.WriteLine("Error: " + "file Format is not the same as Original Format");
                        }
                    }



                }
            }
            catch (Exception ex)
            {

                string myErrorDirectory = ConfigurationManager.AppSettings["WatchPath2"];
                var timestampz0 = DateTime.Now.ToString("dd-mm-yyyyHHmmss");
                using (StreamWriter writetext = new StreamWriter(myErrorDirectory + "Error_Logs_" + timestampz0 + ".txt"))
                {
                    writetext.WriteLine("Error: " + ex.ToString());
                }

            }


        }
        private void updateRmsstutus(string status, string ReadingType, string SubmittedDate, string IDNumber, string AccountNo, string MeterNo, string PodNo, string Reading)
        {

            // updateRmsstutus(status, ReadingType, SubmittedDate, IDNumber, AccountNo, MeterNo, PodNo,Reading);
            using (MeterReadingsDBEntities mr = new MeterReadingsDBEntities())
            {
                if (ReadingType == "ELRC")
                {
                    ReadingType = "Electricity";
                }


                if (ReadingType == "Electricity")
                {
                    ElectricityReading al = new ElectricityReading();

                    UpdateRMSStatus UR = new UpdateRMSStatus();


                    // int newReading = Convert.ToInt32(Reading);

                    var reading = mr.ElectricityReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == Convert.ToDateTime(SubmittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));//&&x.MeterReading== newReading.ToString()));

                    if (reading != null)
                    {
                        var data = mr.ElectricityReadings.Find(reading.Electricity_ID);


                        data.RMSDecision = status;

                        //UR.UpdateStatus(data);
                        mr.Entry(data).State = EntityState.Modified;
                        mr.SaveChanges();
                    }

                }
                else if (ReadingType == "WATER")
                {
                    WaterReading al = new WaterReading();

                    UpdateRMSStatus UR = new UpdateRMSStatus();
                    //int newReading = Convert.ToInt32(Reading);
                    var reading = mr.WaterReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == Convert.ToDateTime(SubmittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));// && x.MeterReading ==(decimal)newReading));

                    if (reading != null)
                    {
                        var data = mr.WaterReadings.Find(reading.Water_ID);


                        data.RMSDecision = status;

                        //  UR.UpdateStatus(data);
                        mr.Entry(data).State = EntityState.Modified;
                        mr.SaveChanges();
                    }
                }
            }

            // throw new NotImplementedException();
        }

        #region Method
        private bool CheckFileExistance(string FullPath, string FileName)
        {
            // Get the subdirectories for the specified directory.'
            bool IsFileExist = false;
            DirectoryInfo dir = new DirectoryInfo(FullPath);
            if (!dir.Exists)
                IsFileExist = false;
            else
            {
                string FileFullPath = Path.Combine(FullPath, FileName);
                if (File.Exists(FileFullPath))
                    IsFileExist = true;
            }
            return IsFileExist;


        }

        public static DateTime UnixTimeToDateTime(long unixtime)
        {
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixtime).ToLocalTime();
            return dtDateTime;
        }
        private void CreateTextFile(string FullPath, string FileName)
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
        public static void Create_ServiceStoptextfile()
        {
            string Destination = ConfigurationManager.AppSettings["WatchPath2"]; //"C:\\tmp\\datafiles\\FileWatcherWinService";
            StreamWriter SW;
            if (Directory.Exists(Destination))
            {
                Destination = System.IO.Path.Combine(Destination, "txtServiceStop_" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
                if (!File.Exists(Destination))
                {
                    SW = File.CreateText(Destination);
                    SW.Close();
                }
            }
            using (SW = File.AppendText(Destination))
            {
                SW.Write("\r\n\n");
                SW.WriteLine("Service Stopped at: " + DateTime.Now.ToString("dd-MM-yyyy H:mm:ss"));
                SW.Close();
            }
        }
        #endregion Method
    }
}
