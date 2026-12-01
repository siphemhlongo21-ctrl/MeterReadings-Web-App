using MeterReadings.Keys;
using MeterReadings.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestClient.Net.Abstractions;
using SweetAlert;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Metadata.Edm;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MeterReadings.Helpers
{
    public class MeterReadingCore
    {
        public MeterReadingCore() { }

        /// <summary>
        /// Gets the list of customer property accounts.
        /// </summary>
        /// <param name="username">The Username</param>
        /// <param name="password">The Password</param>
        /// <param name="controller">The Controller</param>
        /// <returns>Customer Property Accounts</returns>
        public List<CustomerDetailsModel> Get(string username, string password, Controller controller, string typeOfReading)
        {
            List<CustomerDetailsModel> customerDetails = new List<CustomerDetailsModel>();
            List<AccountResponseModel> customerAccounts = new List<AccountResponseModel>();
            try
            {
                string customerAccountsUrl = ConfigurationManager.AppSettings[AppSettingKeys.AccountsEndPoint].ToString();

                var httpClient = new HttpClient()
                {
                    Timeout = new TimeSpan(0, 2, 0)
                };

                var request = new HttpRequestMessage(HttpMethod.Get, customerAccountsUrl);
                var plainTextBytes = Encoding.UTF8.GetBytes(username + ":" + password);
                httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(plainTextBytes));
                httpClient.DefaultRequestHeaders.Add("ContentType", "application/json");

                HttpResponseMessage response = httpClient.GetAsync(customerAccountsUrl).Result;

                string content = string.Empty;
                StreamReader loResponseStream = new StreamReader(response.Content.ReadAsStreamAsync().Result, Encoding.UTF8);

                string response_from_server = loResponseStream.ReadToEnd();
                customerAccounts = JsonConvert.DeserializeObject<List<AccountResponseModel>>(response_from_server);

                if (customerAccounts != null)
                {
                    foreach (var item in customerAccounts)
                    {

                        string Account = item.account.accountNumber;
                        HttpWebResponse responses = null;
                        JObject json = null;

                        string response_from_servers = null;
                        CustomerDetailsModel cm = new CustomerDetailsModel();

                        try
                        {
                            var GetCustomerInfo = ConfigurationManager.AppSettings[AppSettingKeys.PropertyAccountInformation].ToString();

                            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GetCustomerInfo + Account);
                            httpWebRequest.Method = "GET";
                            httpWebRequest.ContentType = "application/json; charset=utf-8";

                            responses = (HttpWebResponse)httpWebRequest.GetResponse();

                            HttpStatusCode statusCode = responses.StatusCode;
                            int nStatusCode = (int)statusCode;

                            if (statusCode == HttpStatusCode.OK)
                            {
                                StreamReader loResponseStreams = new StreamReader(responses.GetResponseStream(), Encoding.UTF8);
                                response_from_servers = loResponseStreams.ReadToEnd();
                                json = JObject.Parse(response_from_servers);

                                CustomerDetails propertyAccountDetails = new CustomerDetails();

                                propertyAccountDetails = JsonConvert.DeserializeObject<CustomerDetails>(response_from_servers);

                                var newval = propertyAccountDetails.Resultsets?.ResultSet1;
                                string ErrorID = null;
                                if (newval != null)
                                {
                                    var record1Count = propertyAccountDetails.Resultsets.ResultSet1.Record1.Count();

                                    if ((propertyAccountDetails.Resultsets.ResultSet1.Record1[0].METER_NUMBER == null) && (record1Count == 1))
                                    {

                                        ErrorID = propertyAccountDetails.Resultsets.ResultSet1.Record1[0].ERROR_ID;
                                        if (ErrorID == "404")
                                        {
                                            SaveError(null, null, "unable to contact Database", null);
                                            controller.ViewBag.ERROR_MSG = propertyAccountDetails.Resultsets.ResultSet1.Record1[0].ERROR_ID;
                                            controller.ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "Unable to contact Database", SweetAlertMessageType.info);
                                        }
                                    }
                                    DateTime? _previousReadDate = null;
                                    if (ErrorID == null)
                                    {
                                        using (MeterReadingsDBEntities meterReadingDbContext = new MeterReadingsDBEntities())
                                        {
                                            for (int i = 0; i < record1Count; i++)
                                            {
                                                string ConnectionNo = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].POD_NO.ToString();
                                                string ConnectionNoLetter = (ConnectionNo).Substring(0, 1);
                                                string MeterNo = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].METER_NUMBER.ToString();
                                                string previousReading = null, previousReadDate = null, ReadType = null, previousReading_Register2 = null;

                                                if (ConnectionNoLetter == "W")
                                                {
                                                    WaterReading reading = meterReadingDbContext.WaterReadings.Where(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim())
                                                                                                              .OrderByDescending(w => w.DateReceived)
                                                                                                              .FirstOrDefault();

                                                    if (reading != null)
                                                    {
                                                        previousReadDate = reading.DateReceived.ToString();
                                                        previousReading = reading.MeterReading.ToString();
                                                        //L.M.20231107 - Only applies to to Electricity reading.
                                                        previousReading_Register2 = "N/A";
                                                    }

                                                    ReadType = ReadingTypeKeys.Water;
                                                }
                                                else if (ConnectionNoLetter == "E")
                                                {
                                                    ElectricityReading reading = meterReadingDbContext.ElectricityReadings.Where(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim())
                                                                                                                          .OrderByDescending(e => e.DateReceived)
                                                                                                                          .FirstOrDefault();

                                                    if (reading != null)
                                                    {
                                                        previousReadDate = reading.DateReceived.ToString();
                                                        previousReading = reading.MeterReading.ToString();
                                                        previousReading_Register2 = (!string.IsNullOrEmpty(reading.Addition_MeterReading)) ? reading.Addition_MeterReading : "N/A";
                                                    }
                                                    ReadType = ReadingTypeKeys.Electricity;
                                                }

                                                string startDate = null, endDate = null;
                                                string DateOfReading = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].READ_DATE;

                                                if (!string.IsNullOrEmpty(DateOfReading))
                                                {
                                                    DateTime day = Convert.ToDateTime(propertyAccountDetails.Resultsets.ResultSet1.Record1[i].READ_DATE);

                                                    endDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                    var calcDay = day.AddDays(-4);

                                                    startDate = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");

                                                }
                                                else if (_previousReadDate != null)
                                                {
                                                    DateTime day = (DateTime)_previousReadDate;

                                                    endDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                    var calcDay = day.AddDays(-4);

                                                    startDate = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");
                                                }

                                                if (typeOfReading != null && typeOfReading != ReadType) continue;
                                                customerDetails.Add(new CustomerDetailsModel
                                                {
                                                    AccountNo = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].CUST_ACC_NO,
                                                    ConnectionNo = ConnectionNo,
                                                    DateReceived = previousReadDate,
                                                    Previous_Meter_Reading = previousReading,
                                                    Previous_Meter_Reading_Register2 = previousReading_Register2,
                                                    MeterNo = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].METER_NUMBER,
                                                    PropertyAddress = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].PROPERTY_ADDRESS,
                                                    ReadingDay = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].READ_DATE,
                                                    DaysAllowed = $"{startDate} - {endDate}",
                                                    DIAL_DIGITS = propertyAccountDetails.Resultsets.ResultSet1.Record1[i].DIAL_DIGITS,
                                                    ReadingType = ReadType

                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string messages = ("Exception: " + ex.Message);
                        }
                        finally
                        {

                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return customerDetails;
        }

        private void SaveError(string CONN_NO, string MeterNo, string msg, string PropertyAddress)
        {
            SystemErrorLog model = new SystemErrorLog();

            try
            {
                using (MeterReadingsDBEntities meterReadingsDB = new MeterReadingsDBEntities())
                {
                    model.ConnectionNo = CONN_NO;
                    string date = DateTime.Now.ToString("yyyy/MM/dd");
                    model.Date = DateTime.ParseExact(date, "yyyy/MM/dd", null);
                    model.Department = null;
                    model.ErrorMessage = msg;
                    model.MeterNo = MeterNo;
                    model.PropertyAddress = PropertyAddress;

                    meterReadingsDB.SystemErrorLogs.Add(model);
                    meterReadingsDB.SaveChanges();
                }
            }
            catch (Exception e)
            {
                var error = e.Message;
            }
        }

        public bool CheckIfReadingExists(string connectionNo)
        {
            bool exists = false;
            try
            {
                using (MeterReadingsDBEntities meterReadingDbContext = new MeterReadingsDBEntities())
                {
                    var reading = meterReadingDbContext.SP(connectionNo)?.FirstOrDefault();
                    exists = reading != null && reading.FLAG == "Y";
                }
            }
            catch (Exception ex)
            {
                var error = ex.Message;
            }
            return exists;
        }
    }
}