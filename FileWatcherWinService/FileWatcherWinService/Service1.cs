using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Timers;
using System.Threading;
using RestSharp;
using FileWatcherWinService.Models;
using Quartz;
using FileWatcherWinService.BL;
using System.Data.Entity;
using Microsoft.SharePoint;

namespace FileWatcherWinService
{
    public partial class FileWatcherService : ServiceBase
    {
        // This is a flag to indicate the service status
        private bool _serviceStarted = false;

        // the thread that will do the work
        private Thread _workerThread;

        string WatchPath1 = ConfigurationManager.AppSettings["WatchPath1"];
        string WatchPath2 = ConfigurationManager.AppSettings["WatchPath2"];
        public FileWatcherService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                // Create worker thread; this will invoke the WorkerFunction
                // when we start it.
                // Since we use a separate worker thread, the main service
                // thread will return quickly, telling Windows that service has started
                ThreadStart st = new ThreadStart(CoreFunction);
                _workerThread = new Thread(st);

                // set flag to indicate worker thread is active
                _serviceStarted = true;

                // start the thread
                _workerThread.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected override void OnStop()
        {
            try
            {
                // flag to tell the worker process to stop
                _serviceStarted = false;

                // give it a little time to finish any pending work
                _workerThread.Join(new TimeSpan(0, 2, 0));
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        private void CoreFunction()
        {
            try
            {
                string schedule = ConfigurationManager.AppSettings["SchedulerTime"];
                var delimiter = new char[] { ':' };
                var time = schedule.Split(delimiter);

                int seconds = 5 * 60;
                while (_serviceStarted)
                {
                    NotificationCore.ProcessReadings();

                    //Using service configured interval
                    //pause the thread to ensure all transactions are committed. 
                    if (_serviceStarted)
                    {
                        Thread.Sleep(new TimeSpan(0, 0, seconds));
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        void fileWatcherWatchDdriveArticleimagefolder_Error(object sender, ErrorEventArgs e)
        {
            try
            {
                var emailHelper = new Email();

                emailHelper.GenerateEmail("Administrator", "lebohang.motloung@durban.gov.za;", "Meter Reading Notification - File Watcher Error", $"File watcher is unable to continue monitoring the directory ({e.GetException()})", "notifyService");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        void fileWatcherWatchDDriveMYdataFolder_Error(object sender, ErrorEventArgs e)
        {
            try
            {
                var emailHelper = new Email();

                emailHelper.GenerateEmail("Administrator", "lebohang.motloung@durban.gov.za;", "Meter Reading Notification - File Watcher Error", $"File watcher is unable to continue monitoring the directory ({e.GetException()})", "notifyService");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// This event monitor folder wheater file created or not.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void fileWatcherWatchDDriveMYdataFolder_Created(object sender, System.IO.FileSystemEventArgs e)
        {
            try
            {
                Thread.Sleep(5000);
                //Then we need to check file is exist or not which is created.
                if (CheckFileExistance(WatchPath2, e.Name))
                {
                    //Then write code for log detail of file in text file.
                    CreateTextFile(WatchPath2, e.Name);
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        /// <summary>
        /// This event monitor folder wheater file created or not.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void fileWatcherWatchDdriveArticleimagefolder_Created(object sender, System.IO.FileSystemEventArgs e)
        {
            try
            {
                Thread.Sleep(1000);
                //Then we need to check file is exist or not which is created.
                if (CheckFileExistance(WatchPath1, e.Name))
                {
                    FileInfo fi = new FileInfo(e.FullPath);
                    string fnwex = Path.GetFileNameWithoutExtension(e.FullPath);

                    string[] fiList = fnwex.Split('_');
                    var timestamp = DateTime.Now.ToFileTime();

                    string extn = fi.Extension;
                    string nfname = timestamp + extn;
                    string myDirectory = ConfigurationManager.AppSettings["LogFiles"];

                    var timestampz0 = DateTime.Now.ToString("dd-mm-yyyyHHmmss");

                    string[] lines = File.ReadAllLines(e.FullPath);

                    // Lis



                    List<string> listOfObjects = new List<string>();
                    listOfObjects.Clear();
                    listOfObjects = System.IO.File.ReadLines(e.FullPath).ToList();

                    using (StreamWriter writetext = new StreamWriter(@myDirectory + fiList[0] + "_Start_Logs_" + timestampz0 + ".txt"))
                    {
                        writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + UnixTimeToDateTime(1553225573655));
                        writetext.WriteLine("====FILE===\n\r");
                        writetext.WriteLine(e.FullPath);
                        for (int i = 0; i < listOfObjects.Count; i++)
                        {
                            writetext.WriteLine(listOfObjects[i]);
                        }

                    }

                    List<String> enl = new List<string>();

                    var list = File.ReadLines(e.FullPath).ToList();
                    var items = new List<string>();
                    Boolean checkFileFormat = false;

                    foreach (var i in list)
                    {
                        String[] columns = i.Split(null).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray(); ;

                        checkFileFormat = true;
                        var cleanColumns = columns.Where(c => c.Length > 1 && !c.Contains("DIAL")).ToList();
                        if (cleanColumns.Count() == 0) continue;

                        string status = cleanColumns[6].Trim(),
                            ReadingType = cleanColumns[3].Trim(),
                            SubmittedDate = cleanColumns[4].Trim(),
                            IDNumber = cleanColumns[9].Trim(),
                            AccountNo = cleanColumns[0].Trim(),
                            MeterNo = cleanColumns[2].Trim(),
                            PodNo = cleanColumns[1].Trim(),
                            Reading = cleanColumns[5].Trim(),
                            RMSStatus = cleanColumns[8].Trim();
                        if (i.Length > 245)
                        {
                            status = cleanColumns[7].Trim();
                            ReadingType = cleanColumns[4].Trim();
                            SubmittedDate = cleanColumns[5].Trim();
                            IDNumber = cleanColumns[11].Trim();
                            AccountNo = cleanColumns[0].Trim();
                            MeterNo = cleanColumns[2].Trim();
                            PodNo = cleanColumns[1].Trim();
                            Reading = cleanColumns[6].Trim();
                            RMSStatus = cleanColumns[10].Trim();
                        }

                        eServicesEntities eservice = new eServicesEntities();
                        var CustomerDetails = eservice.CustomerDetails.FirstOrDefault(x => x.IdentificationNumber == IDNumber);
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

                            if (CustomerDetails != null)
                            {

                                recipientEmail = CustomerDetails.EmailAddress;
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

                                    subject = "Meter Reading Review";

                                    body = $"Please be advised that your {newReadingType} meter reading has NOT been submitted for processing as it is subject to further review. We sincerely apologise for any inconvenience." +
                                        $"<br/ ><br/ >Submitted Reading: {Reading} <br/ >Read Date: {SubmittedDate}";
                                }
                                //Send email                        
                                mail.GenerateEmail(recipientName, recipientEmail, subject, body, referenceId);
                            }
                        }
                        else
                        {
                            if (CustomerDetails != null)
                            {
                                recipientName = "Sir/Madam";
                                recipientEmail = CustomerDetails.EmailAddress;
                                subject = $"Meter Reading Received- [{AccountNo}]";

                                body = $"Thank you for submitting your {newReadingType} reading. Please note that your reading may not be used for billing if a reading recorded by an official meter reader is available for billing." +
                                    $"<br/ ><br/ >Submitted Reading: {Reading} <br/ >Read Date: {SubmittedDate}";

                                //Send email                        
                                mail.GenerateEmail(recipientName, recipientEmail, subject, body, referenceId);
                            }
                        }
                    }
                    #region Old Code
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

                    //                if ((RMSStatus == "Good") || (RMSStatus == "Rejected"))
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

                    //                    if ((RMSStatus == "Good") || (RMSStatus == "Rejected"))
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
                    #endregion
                    if (checkFileFormat == true)
                    {
                        string proccessed = ConfigurationManager.AppSettings["FileDirectoryProccessed"];
                        System.IO.File.Move(e.FullPath, @proccessed + nfname);


                        using (StreamWriter writetext = new StreamWriter(@myDirectory + fiList[0] + "_Logs_" + timestampz0 + ".txt"))
                        {
                            writetext.WriteLine("FileName: " + fiList[0] + extn + " Sent:" + UnixTimeToDateTime(1553225573655));
                        }

                        //Then write code for log detail of file in text file.
                        CreateTextFile(WatchPath1, e.Name);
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

                var submittedDate = Convert.ToDateTime(SubmittedDate);
                if (ReadingType == "Electricity")
                {
                    ElectricityReading al = new ElectricityReading();

                    UpdateRMSStatus UR = new UpdateRMSStatus();


                    // int newReading = Convert.ToInt32(Reading);

                    var reading = mr.ElectricityReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == DbFunctions.TruncateTime(submittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));//&&x.MeterReading== newReading.ToString()));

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
                    var reading = mr.WaterReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == PodNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Date == DbFunctions.TruncateTime(submittedDate) && x.AccountNo == AccountNo && x.MeterNo == MeterNo && x.ConnectionNo == PodNo));// && x.MeterReading ==(decimal)newReading));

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

        private void fileWatcherWatchDDriveMYdataFolder_Changed(object sender, FileSystemEventArgs e)
        {

        }
        public static DateTime UnixTimeToDateTime(long unixtime)
        {
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixtime).ToLocalTime();
            return dtDateTime;
        }

        public static string FormatMobileNo(string mobileNo)
        {
            if (!mobileNo.Trim().Equals(string.Empty))
            {
                if (mobileNo[0] == '0') return "27" + mobileNo.Substring(1).Replace(" ", "");
                else return mobileNo.Replace(" ", "");
            }

            return null;
        }

        public static string sendBulkMessage(List<Sms> smsList)
        {

            var client = new RestClient();
            string zoomBaseUrl = "https://zoomconnect.com/app";
            string zoomApiMethod = "/api/rest/v1/sms/send-bulk.json";

            client.BaseUrl = new Uri(zoomBaseUrl);

            var request = new RestRequest(zoomApiMethod, Method.POST);
            request.AddHeader("email", "jaishankar.boddu@xetgroup.com");
            request.AddHeader("token", "5e39a06d-a9ff-45bb-b2f2-ac5af69b0bea");

            Console.Write(smsList);

            request.RequestFormat = DataFormat.Json;
            request.AddBody(new { sendSmsRequests = smsList });

            RestResponse response = (RestResponse)client.Execute(request);
            var content = response.Content; // raw content as string

            return content;
        }

        private void fileWatcherWatchDdriveArticleimagefolder_Changed(object sender, FileSystemEventArgs e)
        {

        }
    }
}
