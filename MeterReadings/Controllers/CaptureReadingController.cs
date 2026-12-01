using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MeterReadings.Models;
using System.Threading.Tasks;
using System.Data.Entity;
using MeterReadings.DAL;
using System.Web.Script.Serialization;
using MeterReadings.DMS;
using System.Net;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Web.Services;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Configuration;
using SweetAlert;
using MeterReadings.Keys;
using RestClient.Net;
using System.Reflection;
using System.Security.Policy;
using MeterReadings.Helpers;

namespace MeterReadings.Controllers
{
    public class CaptureReadingController : Controller
    {

        private MeterReadingsDBEntities db = new MeterReadingsDBEntities();
        private static string IdNumber = string.Empty;

        //GET: CaptureReading
        [EncryptedActionParameter]
        public ActionResult CaptureReadings(string username, string password)
        {
            Session[SessionKeys.UserName] = username;
            Session[SessionKeys.Password] = password;
            Session[SessionKeys.Encrypt] = SecureActionLinkExtension.Encrypt(new { username, password });
            var isNotificationEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings[AppSettingKeys.EnableNotification]);
            if (isNotificationEnabled)
            {
                ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", ConfigurationManager.AppSettings[AppSettingKeys.NotificationMessage].ToString(), SweetAlertMessageType.info);
                return View();
            }
            List<CustomerDetailsModel> customerDetails = new MeterReadingCore().Get(username, password, this,null);
            return View(customerDetails);
        }

        private List<CustomerDetailsModel> GetCustomerPropertyDetails(string username, string password)
        {
            List<CustomerDetailsModel> CustomerInfo = new List<CustomerDetailsModel>();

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
                                            ViewBag.ERROR_MSG = propertyAccountDetails.Resultsets.ResultSet1.Record1[0].ERROR_ID;
                                            ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "Unable to contact Database", SweetAlertMessageType.info);
                                        }
                                    }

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

                                                    startDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                    var calcDay = day.AddDays(-4);

                                                    endDate = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");

                                                }
                                                CustomerInfo.Add(new CustomerDetailsModel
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
                                else
                                {
                                    ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "One Or More Properties Have Missing Infomation Or No Properties Available", SweetAlertMessageType.info);
                                }
                            }
                        }
                        catch (WebException ex)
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
            return CustomerInfo;
        }
        private ActionResult SaveError(string CONN_NO, string MeterNo, string msg, string PropertyAddress)
        {
            SystemErrorLog model = new SystemErrorLog();

            try
            {
                model.ConnectionNo = CONN_NO;
                string date = DateTime.Now.ToString("yyyy/MM/dd");
                model.Date = DateTime.ParseExact(date, "yyyy/MM/dd", null);
                model.Department = null;
                model.ErrorMessage = msg;
                model.MeterNo = MeterNo;
                model.PropertyAddress = PropertyAddress;

                db.SystemErrorLogs.Add(model);
                db.SaveChanges();
            }

            catch (Exception e)
            {
                var error = e.Message;

            }

            return View();
        }


        private int GetNumberOfRegisterBackEnd(string CAN, string PropAddress, string MeterNo, string PodNo)
        {

            dynamic jsonre = null;

            IdNumber = (string)Session[SessionKeys.IdentificationNumber];
            int count = 0;
            try
            {
                string MultiRegister = ConfigurationManager.AppSettings[AppSettingKeys.MultiRegister];

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(MultiRegister + IdNumber + "&CAN=" + CAN + "&PROPERTY_ADDRESS=" + PropAddress + "&METER_NO=" + MeterNo + "&CONN_NO=" + PodNo);

                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse();


                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    string response_from_server = loResponseStream.ReadToEnd();

                    JObject json = JObject.Parse(response_from_server);

                    if (json.GetValue("Resultsets").HasValues)
                    {
                        count = json["Resultsets"]["ResultSet1"]["Record1"].Count();
                    }
                }

                jsonre = Json(count, JsonRequestBehavior.AllowGet);
            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
            }
            return count;

        }

        public ActionResult FacilityWater()
        {
            return View();
        }
        public ActionResult BrowserValidator()
        {

            return View();
        }

        public ActionResult FacilityElectricity()
        {
            return View();
        }

        private JsonResult getIdNUmber(string IdNumber)
        {
            IdNumber = (string)Session[SessionKeys.IdentificationNumber];

            return Json(IdNumber, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        private JsonResult GetReadingsForcustomer(string ConnectionNo, string MeterNo, string METER_Type)
        {
            var jsonre = (object)null;

            if (METER_Type == "Water")
            {
                WaterReading model = new WaterReading();

                var reading = db.WaterReadings.OrderByDescending(x => x.DateReceived)
                                              .Where(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim())
                                              .FirstOrDefault();

                var jsons = new JavaScriptSerializer().Serialize(reading);

                jsonre = Json(jsons, JsonRequestBehavior.AllowGet);
            }
            else if (METER_Type == "ELCTR")
            {
                ElectricityReading model = new ElectricityReading();

                var reading = db.ElectricityReadings.OrderByDescending(x => x.DateReceived)
                                                    .Where(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim())
                                                    .FirstOrDefault();


                var jsons = new JavaScriptSerializer().Serialize(reading);

                jsonre = Json(jsons, JsonRequestBehavior.AllowGet);
            }

            var json = new JavaScriptSerializer().Serialize(jsonre);

            var dd = Json(json, JsonRequestBehavior.AllowGet);


            return dd;
        }


        public ActionResult YourAction()
        {
            string returlUrl = ConfigurationManager.AppSettings[AppSettingKeys.eServicesLogin].ToString();
            return Json(new { url = returlUrl });
        }


    }
}