using C8.Whisperer.Mvc.Helpers;
using MeterReadings.Constants;
using MeterReadings.DAL;
using MeterReadings.DMS;
using MeterReadings.Helpers;
using MeterReadings.Keys;
using MeterReadings.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SweetAlert;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.Services;
using static System.Net.WebRequestMethods;

namespace MeterReadings.Controllers
{
    public class WaterController : Controller
    {
        private rms_analyticsEntities dbs = new rms_analyticsEntities();
        JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
        private MeterReadingsDBEntities db = new MeterReadingsDBEntities();

        private static string IdNumber, username, password = string.Empty;

        // GET: CaptureReading
        public ActionResult Test()
        {
            return View();
        }

        // [Authorize(Roles = "Customers")]
        public ActionResult CaptureWater()
        {


            username = (string)Session["username"];

            password = (string)Session["password"];


            return View(getCustomerPropertyDetails(username, password));
        }

        //get all customer details
        //[Authorize(Roles = "Customers")]
        private List<CustomerDetailsModel> getCustomerPropertyDetails(string username, string password)
        {


            List<CustomerDetailsModel> CustomerInfo = new List<CustomerDetailsModel>();
            //  new CR Account Number

            List<AccountResponseModel> modelzz = new List<AccountResponseModel>();
            try
            {
                var GetCustomerAccount = ConfigurationManager.AppSettings["GetAccountNumber"].ToString();

                string url = String.Format(GetCustomerAccount); //here I have the correct url for my API

                HttpMessageHandler handler = new HttpClientHandler()
                {
                };

                var httpClient = new HttpClient(handler)
                {
                    BaseAddress = new Uri(url),
                    Timeout = new TimeSpan(0, 2, 0)
                };

                httpClient.DefaultRequestHeaders.Add("ContentType", "application/json");

                //This is the key section you were missing    
                // var plainTextBytes = System.Text.Encoding.UTF8.GetBytes("sashinlutchan:P@ssw0rd1"); // username and pass
                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(username + ":" + password); // username and pass
                string val = System.Convert.ToBase64String(plainTextBytes);
                httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + val);

                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                string content = string.Empty;


                //using (StreamReader stream = new StreamReader(response.Content.ReadAsStreamAsync().Result))
                //{
                //    content = stream.ReadToEnd();
                //}


                StreamReader loResponseStream = new StreamReader(response.Content.ReadAsStreamAsync().Result, Encoding.UTF8);

                string response_from_server = loResponseStream.ReadToEnd();
                // JArray json = JArray.Parse(response_from_server);
                //JObject jObject = JObject.Parse(response_from_server);
                modelzz = JsonConvert.DeserializeObject<List<AccountResponseModel>>(response_from_server);
                //     int count2 = json.Count();


                if (modelzz != null)
                {
                    foreach (var item in modelzz)
                    {

                        string Account = item.account.accountNumber;


                        #region
                        //id = (string)Session["r"];
                        HttpWebResponse responses = null;
                        JObject json = null;
                        //Encoding enc = UTF8Encoding;
                        string response_from_servers = null;

                        CustomerDetailsModel cm = new CustomerDetailsModel();

                        try
                        {
                            var GetCustomerInfo = ConfigurationManager.AppSettings["GetCustomerInfo"].ToString();

                            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GetCustomerInfo + Account);

                            httpWebRequest.Method = "GET";
                            httpWebRequest.ContentType = "application/json; charset=utf-8";

                            responses = (HttpWebResponse)httpWebRequest.GetResponse();
                            HttpStatusCode statusCode = responses.StatusCode;

                            int nStatusCode = (int)statusCode;


                            if (nStatusCode == 200)
                            {
                                StreamReader loResponseStreams = new StreamReader(responses.GetResponseStream(), Encoding.UTF8);

                                response_from_servers = loResponseStreams.ReadToEnd();



                                json = JObject.Parse(response_from_servers);

                                CustomerDetails modelz = new CustomerDetails();

                                modelz = JsonConvert.DeserializeObject<CustomerDetails>(response_from_servers);
                                var newval = modelz.Resultsets?.ResultSet1;
                                string ErrorID = null;
                                if (newval != null)
                                {
                                    var record1Count = modelz.Resultsets.ResultSet1.Record1.Count();

                                    if ((modelz.Resultsets.ResultSet1.Record1[0].METER_NUMBER == null) && (record1Count == 1))
                                    {

                                        ViewBag.ERROR_MSG = modelz.Resultsets.ResultSet1.Record1[0].ERROR_ID;

                                        ErrorID = modelz.Resultsets.ResultSet1.Record1[0].ERROR_ID;
                                        if (ErrorID == "404")
                                        {
                                            SaveError(null, null, "unable to contact Database", null);
                                            ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "unable to contact Database", SweetAlertMessageType.info);
                                        }
                                        if (ErrorID != null)
                                        {

                                        }
                                        else
                                        {
                                            ViewBag.ERROR_MSG = modelz.Resultsets.ResultSet1.Record1[0].ERROR_ID;
                                            ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "Result Not Found", SweetAlertMessageType.info);
                                        }



                                        //return CustomerInfo.ToList();
                                    }

                                    if (ErrorID == null)
                                    {
                                        for (int i = 0; i < record1Count; i++)
                                        {
                                            string ConnectionNo = modelz.Resultsets.ResultSet1.Record1[i].POD_NO.ToString();
                                            string ConnectionNoLetter = (ConnectionNo).Substring(0, 1);

                                            string MeterNo = modelz.Resultsets.ResultSet1.Record1[i].METER_NUMBER.ToString();
                                            string DateOfReading = string.Empty;

                                            string previousReading = null, previousReadDate = null, ReadType = null, previousReading_Register2 = null;
                                            if (ConnectionNoLetter == "W")
                                            {
                                                WaterReading model = new WaterReading();

                                                var reading = db.WaterReadings.OrderByDescending(x => x.DateReceived).FirstOrDefault(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim());

                                                if (reading != null)
                                                {
                                                    DateOfReading = reading.Date.ToString();
                                                    previousReadDate = reading.DateReceived.ToString();
                                                }
                                                if (reading != null)
                                                {
                                                    previousReading = reading.MeterReading.ToString();
                                                }

                                                previousReading_Register2 = "N/A";

                                                ReadType = "Water";
                                            }
                                            else if (ConnectionNoLetter == "E")
                                            {
                                                ElectricityReading model = new ElectricityReading();

                                                var reading = db.ElectricityReadings.OrderByDescending(x => x.DateReceived).FirstOrDefault(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim());
                                                if (reading != null)
                                                {
                                                    DateOfReading = reading.Date.ToString();
                                                    previousReadDate = reading.DateReceived.ToString();
                                                }
                                                if (reading != null)
                                                {
                                                    Int64 mt = Convert.ToInt64(Math.Floor(Convert.ToDouble(reading.MeterReading)));
                                                    previousReading = mt.ToString();

                                                    //previousReading = reading.MeterReading.ToString();
                                                }



                                                ReadType = "Electricity";
                                            }

                                            string displayDate = null, displayDate2 = null;
                                            DateOfReading = string.IsNullOrEmpty(modelz.Resultsets.ResultSet1.Record1[i].READ_DATE) ? DateOfReading :
                                                modelz.Resultsets.ResultSet1.Record1[i].READ_DATE;

                                            if (!string.IsNullOrEmpty(DateOfReading))
                                            {
                                                DateTime day = Convert.ToDateTime(modelz.Resultsets.ResultSet1.Record1[i].READ_DATE);
                                                displayDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                var calcDay = day.AddDays(-4);

                                                displayDate2 = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");
                                            }
                                            else
                                            {
                                                DateTime day = Convert.ToDateTime("1900-01-01");
                                                displayDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                var calcDay = day.AddDays(-4);

                                                displayDate2 = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");
                                            }



                                            if (ReadType == "Water")
                                            {
                                                CustomerInfo.Add(new CustomerDetailsModel
                                                {

                                                    AccountNo = modelz.Resultsets.ResultSet1.Record1[i].CUST_ACC_NO,

                                                    ConnectionNo = ConnectionNo,

                                                    DateReceived = previousReadDate,
                                                    Previous_Meter_Reading = previousReading,

                                                    MeterNo = modelz.Resultsets.ResultSet1.Record1[i].METER_NUMBER,

                                                    PropertyAddress = modelz.Resultsets.ResultSet1.Record1[i].PROPERTY_ADDRESS,
                                                    ReadingDay = modelz.Resultsets.ResultSet1.Record1[i].READ_DATE,
                                                    DaysAllowed = displayDate2 + " - " + displayDate,
                                                    DIAL_DIGITS = modelz.Resultsets.ResultSet1.Record1[i].DIAL_DIGITS,
                                                    ReadingType = ReadType

                                                });
                                            }


                                        }
                                    }

                                    else if (ErrorID != null)
                                    {
                                        //ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "Some Of Your Properties Have Missing Infomation", SweetAlertMessageType.info);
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



                        #endregion

                    }
                }


            }
            catch (Exception ex)
            {

                //throw;
            }





            return CustomerInfo.ToList();



        }


        public ActionResult ConsumptionHistory()
        {
            return View();
        }

        public ActionResult WaterConsumptionHistory()
        {
            IdNumber = (string)Session["r"];
            username = (string)Session["username"];

            password = (string)Session["password"];
            return View(getCustomerPropertyDetails(username, password));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CaptureWater(WaterReading waterReading, string AccountNo, string PropertAddress, string ReadDayy, string MeterNo, string ConnectionNo, string MeterReading, string Date, string limitvalue, string limitvalueCDA)
        {
            WaterReading model = new WaterReading();
            string id = (string)Session["r"];

            if (PostToRms(Date, waterReading.MeterNo, waterReading.MeterReading.ToString(), ConnectionNo) == null)
            {
                try
                {
                    string reg1 = (waterReading.MeterReading).ToString();

                    if (!System.Text.RegularExpressions.Regex.IsMatch(reg1, "^[0-9]*$")) throw new Exception("Invalid Reading Input");

                    model.ReadingDay = ReadDayy;
                    model.PropertyAddress = PropertAddress;
                    model.AccountNo = AccountNo;
                    model.ConnectionNo = ConnectionNo;
                    model.Date = Convert.ToDateTime(Date);
                    model.MeterNo = waterReading.MeterNo;
                    model.DaysAllowed = ReadDayy + DateTime.Now.Month + DateTime.Now.Year;
                    model.MeterReading = waterReading.MeterReading;
                    model.CDA_Register1 = limitvalueCDA;
                    model.DateReceived = DateTime.Now;
                    model.ErrorMessage = "Your Reading Was Submitted";

                    string limit = limitvalue;


                    if (limit == "WithIn")
                    {
                        model.Validity = "Valid";
                    }
                    else if ((limit == "Higher") || (limit == "Lower"))
                    {
                        model.MeterReadingStatus = "Not Viewed";
                        model.Validity = "Invalid";
                    }

                    if (Session[SessionConstants.DocumentName] != null && Session[SessionConstants.DocumentLink] != null)
                    {
                        model.MeterReadingStatus = "Not Viewed";
                        model.DocumentName = Session[SessionConstants.DocumentName].ToString();
                        model.DocumentLink = Session[SessionConstants.DocumentLink].ToString();
                    }
                    else
                    {
                        model.MeterReadingStatus = "No Photo";
                    }

                    db.WaterReadings.Add(model);
                    db.SaveChanges();

                    ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("success", "Your Reading Was Submitted", SweetAlertMessageType.success);

                    IdNumber = (string)Session["r"];
                }
                catch (Exception e)
                {
                    var error = e.Message;

                }
            }
            else
            {
                try
                {
                    string reg1 = (waterReading.MeterReading).ToString();

                    if (!System.Text.RegularExpressions.Regex.IsMatch(reg1.Trim(), "^[0-9]*$")) throw new Exception("Invalid Reading Input");

                    model.ReadingDay = ReadDayy;
                    model.PropertyAddress = PropertAddress;
                    model.AccountNo = AccountNo;
                    model.ConnectionNo = ConnectionNo;
                    model.Date = Convert.ToDateTime(Date);
                    model.MeterNo = waterReading.MeterNo;

                    model.DaysAllowed = ReadDayy + DateTime.Now.Month + DateTime.Now.Year;

                    model.MeterReading = waterReading.MeterReading;

                    model.CDA_Register1 = limitvalueCDA;

                    model.DateReceived = DateTime.Now;

                    string ReadingStatus = (string)Session["ReadingStatus"];

                    model.ErrorMessage = ReadingStatus;

                    string limit = limitvalue;


                    if (limit == "WithIn")
                    {
                        model.Validity = "Failed";
                    }
                    else if ((limit == "Higher") || (limit == "Lower"))
                    {
                        model.MeterReadingStatus = "Not Viewed";
                        model.Validity = "Failed";
                    }

                    if (Session[SessionConstants.DocumentName] != null && Session[SessionConstants.DocumentLink] != null)
                    {
                        model.MeterReadingStatus = "Not Viewed";
                        model.DocumentName = Session[SessionConstants.DocumentName].ToString();
                        model.DocumentLink = Session[SessionConstants.DocumentLink].ToString();
                    }
                    else
                    {
                        model.MeterReadingStatus = "No Photo";
                    }

                    SaveErrorOnCapture(ConnectionNo,Date, MeterNo, ReadingStatus, PropertAddress);


                    ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Your Reading Was Not Submitted", "An Error Has Been Detected. This Has Been Directed To Water Department To Be Resolved.", SweetAlertMessageType.error);
                }
                catch (Exception e)
                {
                    var error = e.Message;

                }
            }
            username = (string)Session[SessionKeys.UserName];
            password = (string)Session[SessionKeys.Password];
            List<CustomerDetailsModel> customerDetails = new MeterReadingCore().Get(username, password, this, ReadingTypeKeys.Water);
            return View(customerDetails);
        }

        private string PostToRms(string Date, string MeterNo, string READINGS_REG1, string ConnectionNo)
        {
            IdNumber = (string)Session["r"];
            HttpWebResponse response = null;
            JObject json = null;

            string response_from_server = null;
            string SCode = null;
            try
            {
                //LM.20260310 - Ensure there are no future Dates.
                string newdate = Convert.ToDateTime(Date) > DateTime.Now ? DateTime.Now.ToString("yyyy-MM-dd") : Convert.ToDateTime(Date).ToString("yyyy-MM-dd");

                string nowDate = DateTime.Now.ToString("yyyy-MM-dd");
                string nowTime = DateTime.Now.ToString("HH:mm:ss");

                var SubmitWater = ConfigurationManager.AppSettings["SubmitWater"].ToString();

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(SubmitWater + MeterNo + "&READ_DATE=" + newdate + "&READINGS_REG1=" + READINGS_REG1 + "&READING_INPUT_DATE=" + nowDate + "&READING_INPUT_TIME=" + nowTime + "&CONN_NO=" + ConnectionNo);


                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();

                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    response_from_server = loResponseStream.ReadToEnd();
                    json = JObject.Parse(response_from_server);
                }

            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
                throw new WebException(messages, ex);
            }

            var count = 0;
            if (json != null && json["Resultsets"].HasValues)
                count = (json["Resultsets"]["ResultSet1"]).Count();

            for (int i = 0; i < count; i++)
            {

                string ReadingStatus = (string)json["Resultsets"]["ResultSet1"]["Record1"][i]["ERROR_MSG"];

                Session["ReadingStatus"] = ReadingStatus;

                SCode = (string)json["Resultsets"]["ResultSet1"]["Record1"][i]["ERROR_ID"];

            }

            var jsonre = Json(response_from_server, JsonRequestBehavior.AllowGet);

            return SCode;
        }


        private ActionResult SaveErrorOnCapture(string CONN_NO,string Date, string MeterNo, string msg, string PropertyAddress)
        {
            ErrorLog model = new ErrorLog();

            try
            {
                model.ConnectionNo = CONN_NO;
                model.Date = Convert.ToDateTime(Date);
                model.Department = "Water";
                model.ErrorMessage = msg;
                model.MeterNo = MeterNo;
                model.PropertyAddress = PropertyAddress;

                db.ErrorLogs.Add(model);
                db.SaveChanges();
            }

            catch (Exception e)
            {
                var error = e.Message;

            }

            return View();
        }


        private ActionResult SaveError(string CONN_NO, string MeterNo, string msg, string PropertyAddress)
        {
            SystemErrorLog model = new SystemErrorLog();

            try
            {
                model.ConnectionNo = CONN_NO;
                string date = DateTime.Now.ToString("yyyy/MM/dd");
                model.Date = DateTime.ParseExact(date, "yyyy/MM/dd", null);
                model.Department = "Water";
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

        public JsonResult GetConsumption(String DateFrom, String DateTo, String PODNO, String MeterNo, string Token)
        {

            var captchaHelper = new CaptchaHelper();

            List<string> ConsumptionArray = new List<string>();

            if (!captchaHelper.ValidateCaptcha(Token)) Console.WriteLine("Missing token");


            HttpWebResponse response = null;
            JObject json = null;

            string response_from_server = null;

            try
            {

                var WaterActualHistory = ConfigurationManager.AppSettings["WaterActualHistory"].ToString();

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(WaterActualHistory + PODNO + "&METER_NO=" + MeterNo + "&PERIOD_FROM=" + DateFrom + "&PERIOD_TO=" + DateTo);


                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();
                HttpStatusCode statusCode = response.StatusCode;

                int nStatusCode = (int)statusCode;


                if (nStatusCode == 200)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    response_from_server = loResponseStream.ReadToEnd();



                    json = JObject.Parse(response_from_server);

                    if (string.IsNullOrEmpty(json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"].ToString())) return null;

                    var Conc = json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"][0].Count();

                    if (Conc != 0)
                    {
                        var ConsumptionData = json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"][0]["column"];

                        for (int i = 0; i < ConsumptionData.Count(); i++)
                        {
                            ConsumptionArray.Add(ConsumptionData[i].ToString());
                        }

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
            var ConsumptionList = ConsumptionArray;
            var js = JsonConvert.SerializeObject(ConsumptionList, _jsonSetting);
            var jsonResults = Json(js, JsonRequestBehavior.AllowGet);

            return jsonResults;
        }


        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };

        private JsonResult getRateNumber(string id)
        {
            IdNumber = (string)Session["r"];
            HttpWebResponse response = null;
            JObject json = null;
            //Encoding enc = UTF8Encoding;
            string response_from_server = null;

            try
            {
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://10.10.7.101:5129/getRateNumbers?IDNumber=" + IdNumber);
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();
                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    response_from_server = loResponseStream.ReadToEnd();


                    json = JObject.Parse(response_from_server);
                    json = null;
                }
            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
            }
            finally
            {

            }

            //javaScriptSerializer();

            var jsonre = Json(response_from_server, JsonRequestBehavior.AllowGet);

            return jsonre;
        }


        private JsonResult getLimits()
        {
            IdNumber = (string)Session["r"];
            HttpWebResponse response = null;
            JObject json = null;
            //Encoding enc = UTF8Encoding;
            string response_from_server = null;

            try
            {
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://10.10.7.101:55992/Limits?PRODUCT_CODE=ELRC0005PP&SERVICE_UNIT_CODE=ELRC&variant1=7");
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();

                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    response_from_server = loResponseStream.ReadToEnd();

                    json = JObject.Parse(response_from_server);


                    int count = json["getLimitsResponse"]["getLimitsResp_Details"].Count();

                    for (int i = 0; i < count; i++)
                    {
                        string low = (string)json["getLimitsResponse"]["getLimitsResp_Details"][i]["LOWER_LIMIT"];
                        string upper = (string)json["getLimitsResponse"]["getLimitsResp_Details"][i]["UPPER_LIMIT"];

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

            var jsonre = Json(response_from_server, JsonRequestBehavior.AllowGet);

            return jsonre;
        }

        [HttpPost]
        public JsonResult GetReading(ReadingRequest model)
        {
            var captchaHelper = new CaptchaHelper();
            if (!captchaHelper.ValidateCaptcha(model.Token)) Console.WriteLine("Missing token");

            var result = new MeterReadingCore().CheckIfReadingExists(model.ConnectionNo) ? "no" : "yes";
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetReadingsForcustomer(string ConnectionNo, string MeterNo, string Token)
        {
            dynamic jsonre = null;

            var captchaHelper = new CaptchaHelper();
            if (captchaHelper.ValidateCaptcha(Token))
            {
                WaterReading model = new WaterReading();

                var reading = db.WaterReadings.LastOrDefault(x => (x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim()));

                var jsons = new JavaScriptSerializer().Serialize(reading);

                jsonre = Json(jsons, JsonRequestBehavior.AllowGet);

            }
            return jsonre;
        }

        [HttpPost]
        public JsonResult CurrentDailyAvarageElec(ReadingAverageRequest model)
        {
            var captchaHelper = new CaptchaHelper();
            if (!captchaHelper.ValidateCaptcha(model.Token)) Console.WriteLine("Missing token");

            var CurrentDailyAvarageWater = ConfigurationManager.AppSettings[AppSettingKeys.CurrentDailyAvarageElectricity];

            using (HttpClient client = new HttpClient())
            {
                string requestUrl = $"{CurrentDailyAvarageWater}/CurrentDailyAvarageWater?DEPT={model.Department}" +
                                    $"&CONN_NO={model.ConnectionNumber}" +
                                    $"&METERNO={model.MeterNumber}" +
                                    $"&READING={model.Reading}" +
                                    $"&PRESENT_DATE={DateTime.Now:yyyy-MM-dd}";

                var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                var response = client.SendAsync(request).Result;
                response.EnsureSuccessStatusCode();
                Console.WriteLine(response.Content.ReadAsStringAsync().Result);

                string result = response.Content.ReadAsStringAsync().Result;
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult YourAction()
        {
            // ...

            var eServicesLogin = ConfigurationManager.AppSettings["eServicesLogin"].ToString();

            return Json(new { url = eServicesLogin });
        }

    }
}