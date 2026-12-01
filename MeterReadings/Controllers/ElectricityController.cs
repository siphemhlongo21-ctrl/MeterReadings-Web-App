using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MeterReadings.Models;
using System.Web.Script.Serialization;
using System.Net;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SweetAlert;
using C8.Whisperer.Mvc.Helpers;
using System.Configuration;
using System.Net.Http;
using System.Web.UI.WebControls;
using MeterReadings.Keys;
using MeterReadings.Helpers;
//using System.Web.Http;

namespace MeterReadings.Controllers
{
    public class ElectricityController : Controller
    {
        private rms_analyticsEntities dbs = new rms_analyticsEntities();
        JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
        private MeterReadingsDBEntities db = new MeterReadingsDBEntities();

        private static string IdNumber, username, password = string.Empty;

        public ActionResult CaptureElectricity()
        {
            username = (string)Session[SessionKeys.UserName];
            password = (string)Session[SessionKeys.Password];

            List<CustomerDetailsModel> customerDetails = new MeterReadingCore().Get(username, password, this, ReadingTypeKeys.Electricity);
            return View(customerDetails);
        }

        private List<CustomerDetailsModel> GetCustomerPropertyDetails(string username, string password)
        {

            List<CustomerDetailsModel> CustomerInfo = new List<CustomerDetailsModel>();
            List<AccountResponseModel> modelzz = new List<AccountResponseModel>();
            try
            {
                var GetCustomerAccount = ConfigurationManager.AppSettings[AppSettingKeys.AccountsEndPoint].ToString();

                string url = String.Format(GetCustomerAccount); //here I have the correct url for my API
                var httpClient = new HttpClient()
                {
                    BaseAddress = new Uri(url),
                    Timeout = new TimeSpan(0, 2, 0)
                };

                httpClient.DefaultRequestHeaders.Add("ContentType", "application/json");

                var plainTextBytes = Encoding.UTF8.GetBytes(username + ":" + password); // username and pass
                string val = Convert.ToBase64String(plainTextBytes);
                httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + val);

                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                string content = string.Empty;

                StreamReader loResponseStream = new StreamReader(response.Content.ReadAsStreamAsync().Result, Encoding.UTF8);

                string response_from_server = loResponseStream.ReadToEnd();

                modelzz = JsonConvert.DeserializeObject<List<AccountResponseModel>>(response_from_server);

                if (modelzz != null)
                {
                    foreach (var item in modelzz)
                    {
                        string Account = item.account.accountNumber;
                        #region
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

                            if (response.StatusCode == HttpStatusCode.OK)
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
                                            SaveError(null,DateTime.Now.ToString("yyyy-mm-dd"), null, "unable to contact Database", null);
                                            ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Info", "unable to contact Database", SweetAlertMessageType.info);
                                        }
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
                                                    Int64 mt = Convert.ToInt64(Math.Floor(Convert.ToDouble(reading.MeterReading)));
                                                    previousReading = mt.ToString();

                                                }

                                                int NumberOfRegister = GetNumberOfRegisterBackEnd(modelz.Resultsets.ResultSet1.Record1[i].CUST_ACC_NO.ToString(), modelz.Resultsets.ResultSet1.Record1[i].PROPERTY_ADDRESS.ToString(), MeterNo, ConnectionNo);


                                                if (NumberOfRegister == 1)
                                                {
                                                    previousReading_Register2 = "N/A";
                                                }
                                                else if (NumberOfRegister > 1)
                                                {
                                                    var readings = db.ElectricityReadings.OrderByDescending(x => x.DateReceived).FirstOrDefault(x => x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim() && x.Addition_MeterReading != null && x.Addition_MeterReading != "");


                                                    if (readings != null)
                                                    {
                                                        Int64 mt = Convert.ToInt64(Math.Floor(Convert.ToDouble(reading.Addition_MeterReading)));

                                                        previousReading_Register2 = mt.ToString();
                                                        //reading.Addition_MeterReading;
                                                    }
                                                }
                                                else
                                                {
                                                    previousReading_Register2 = "N/A";
                                                }


                                                ReadType = "Electricity";
                                            }

                                            string displayDate = null, displayDate2 = null;
                                            DateOfReading = string.IsNullOrEmpty(modelz.Resultsets.ResultSet1.Record1[i].READ_DATE) ? DateOfReading :
                                                modelz.Resultsets.ResultSet1.Record1[i].READ_DATE;

                                            if (!string.IsNullOrEmpty(DateOfReading))
                                            {
                                                DateTime day = Convert.ToDateTime(DateOfReading);
                                                displayDate = day.ToString("dd") + " " + day.ToString("MMMM");

                                                var calcDay = day.AddDays(-4);

                                                displayDate2 = calcDay.ToString("dd") + " " + calcDay.ToString("MMMM");
                                            }

                                            if (ReadType == "Electricity")
                                            {
                                                CustomerInfo.Add(new CustomerDetailsModel
                                                {

                                                    AccountNo = modelz.Resultsets.ResultSet1.Record1[i].CUST_ACC_NO,

                                                    ConnectionNo = ConnectionNo,

                                                    DateReceived = previousReadDate,
                                                    Previous_Meter_Reading = previousReading,
                                                    Previous_Meter_Reading_Register2 = previousReading_Register2,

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
        private int GetNumberOfRegisterBackEnd(string CAN, string PropAddress, string MeterNo, string PodNo)
        {

            dynamic jsonre = null;

            var captchaHelper = new CaptchaHelper();


            IdNumber = (string)Session["r"];
            //IdNumber = "7402205177083";
            HttpWebResponse response = null;
            JObject json = null;
            //Encoding enc = UTF8Encoding;
            string response_from_server = null;
            int count = 0;
            try
            {
                var MultiRegister = ConfigurationManager.AppSettings["MultiRegister"].ToString();

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(MultiRegister + IdNumber + "&CAN=" + CAN + "&PROPERTY_ADDRESS=" + PropAddress + "&METER_NO=" + MeterNo + "&CONN_NO=" + PodNo);
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
            }
            finally
            {
                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    response_from_server = loResponseStream.ReadToEnd();

                    json = JObject.Parse(response_from_server);

                    if (json["Resultsets"].HasValues)
                        count = json["Resultsets"]["ResultSet1"]["Record1"].Distinct().Count();
                }

                jsonre = Json(count, JsonRequestBehavior.AllowGet);

            }
            return count;

        }

        public ActionResult ElectricityConsumptionHistory()
        {
            username = (string)Session[SessionKeys.UserName];
            password = (string)Session[SessionKeys.Password];

            List<CustomerDetailsModel> customerDetails = new MeterReadingCore().Get(username, password, this, ReadingTypeKeys.Electricity);
            return View(customerDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CaptureElectricity(ElectricityReading electricityReading, string AccountNo, string PropertAddress, string ReadDayy, string MeterNo, string ConnectionNo, string Date, string limitvalue, string Addition_MeterNo, string DocumentLink, string AdditionalDocumentLink, string limitvalueCDA2, string limitvalueCDA)
        {
            ElectricityReading model = new ElectricityReading();

            //saveToRms
            if (PostToRms(Date, electricityReading.MeterNo, electricityReading.MeterReading, electricityReading.Addition_MeterReading, "", ConnectionNo, Addition_MeterNo) == null)
            {
                try
                {
                    string reg1 = electricityReading.MeterReading;
                    if (!System.Text.RegularExpressions.Regex.IsMatch(reg1.Trim(), "^[0-9]*$")) throw new Exception("Invalid Reading Input");

                    model.ReadingDay = ReadDayy.Trim();
                    model.PropertyAddress = PropertAddress.Trim();
                    model.AccountNo = AccountNo.Trim();
                    model.ConnectionNo = ConnectionNo.Trim();
                    model.Date = Convert.ToDateTime(Date);

                    model.MeterNo = electricityReading.MeterNo.Trim();
                    model.IsRegister = electricityReading.IsRegister;
                    model.MeterReading = electricityReading.MeterReading.Trim();
                    model.Addition_MeterReading = Addition_MeterNo;
                    model.CDA_Register1 = limitvalueCDA;
                    model.CDA_Register2 = limitvalueCDA2;
                    model.DocumentLink = DocumentLink == "" ? null : DocumentLink;
                    model.AdditionalDocumentLink = AdditionalDocumentLink == "" ? null : AdditionalDocumentLink;
                    model.DateReceived = DateTime.Now;
                    model.DaysAllowed = ReadDayy + DateTime.Now.Month + DateTime.Now.Year;

                    string limit = limitvalue;
                    if (limit == LimitTypeKeys.WithinRange)
                        model.Validity = "Valid";
                    else
                        model.Validity = "Invalid";

                    if (DocumentLink != "")
                    {
                        model.MeterReadingStatus = "Not Viewed";
                    }
                    else
                    {
                        model.MeterReadingStatus = "No Photo";
                    }

                    if (AdditionalDocumentLink != "")
                    {
                        if (Addition_MeterNo != "")
                        {
                            model.MeterReadingAdditionalStatus = "Not Viewed";
                        }
                    }
                    else
                    {
                        model.MeterReadingAdditionalStatus = "No Photo";
                    }
                    model.ErrorMessage = "Your Reading Was Submitted";
                    Session.Remove("DocumentName");

                    db.ElectricityReadings.Add(model);
                    db.SaveChanges();

                    DocumentLink = null;
                    AdditionalDocumentLink = null;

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
                    string reg1 = electricityReading.MeterReading;

                    if (!System.Text.RegularExpressions.Regex.IsMatch(reg1.Trim(), "^[0-9]*$")) throw new Exception("Invalid Reading Input");

                    model.ReadingDay = ReadDayy.Trim();
                    model.PropertyAddress = PropertAddress.Trim();
                    model.AccountNo = AccountNo.Trim();
                    model.ConnectionNo = ConnectionNo.Trim();
                    model.Date = Convert.ToDateTime(Date);

                    model.MeterNo = electricityReading.MeterNo.Trim();
                    model.IsRegister = electricityReading.IsRegister;
                    model.MeterReading = electricityReading.MeterReading.Trim();
                    model.Addition_MeterReading = Addition_MeterNo;

                    model.CDA_Register1 = limitvalueCDA;
                    model.CDA_Register2 = limitvalueCDA2;

                    if (DocumentLink == "")
                    {
                        model.DocumentLink = null;
                    }
                    else
                    {
                        model.DocumentLink = DocumentLink;
                    }

                    if (AdditionalDocumentLink == "")
                    {
                        model.AdditionalDocumentLink = null;
                    }
                    else
                    {
                        if (Addition_MeterNo != "")
                        {
                            model.AdditionalDocumentLink = AdditionalDocumentLink;
                        }
                    }
                    model.DateReceived = DateTime.Now;
                    model.DaysAllowed = ReadDayy + DateTime.Now.Month + DateTime.Now.Year;
                    string ReadingStatus = (string)Session[SessionKeys.ReadingStatus];
                    model.ErrorMessage = ReadingStatus;
                    string limit = limitvalue;
                    model.Validity = "Failed";

                    if (DocumentLink != "")
                    {
                        model.MeterReadingStatus = "Not Viewed";
                    }
                    else
                    {
                        model.MeterReadingStatus = "No Photo";
                    }

                    if (AdditionalDocumentLink != "")
                    {
                        if (Addition_MeterNo != "")
                        {
                            model.MeterReadingAdditionalStatus = "Not Viewed";
                        }
                    }
                    else
                    {
                        model.MeterReadingAdditionalStatus = "No Photo";
                    }
                    Session.Remove("DocumentName");

                    SaveErrorOnCapture(ConnectionNo,Date, MeterNo, ReadingStatus, PropertAddress);

                    DocumentLink = null;
                    AdditionalDocumentLink = null;

                    ViewBag.SweetAlertShowMessage = SweetAlertHelper.ShowMessage("Your Reading Was Not Submitted", "An Error Has Been Detected. This Has Been Directed To Electricity Department To Be Resolved.", SweetAlertMessageType.error);
                    IdNumber = (string)Session[SessionKeys.IdentificationNumber];
                }
                catch (Exception e)
                {
                    var error = e.Message;
                }
            }
            username = (string)Session[SessionKeys.UserName];
            password = (string)Session[SessionKeys.Password];
            List<CustomerDetailsModel> customerDetails = new MeterReadingCore().Get(username, password, this, ReadingTypeKeys.Electricity);

            return View(customerDetails);

        }


        private string PostToRms(string Date, string MeterNo, string READINGS_REG1, string READINGS_REG2, string READINGS_REG3, string ConnectionNo, string Addition_MeterNo)
        {
            IdNumber = (string)Session["r"];
            JObject json = null;
            string response_from_server = null;
            string SCode = null;
            try
            {
                //LM.20260310 - Ensure there are no future Dates.
                string newdate = Convert.ToDateTime(Date) > DateTime.Now ? DateTime.Now.ToString("yyyy-MM-dd") : Convert.ToDateTime(Date).ToString("yyyy-MM-dd");

                string nowDate = DateTime.Now.ToString("yyyy-MM-dd");
                string nowTime = DateTime.Now.ToString("HH:mm:ss");

                var SubmitElectricity = ConfigurationManager.AppSettings[AppSettingKeys.SubmitElectricity];

                //L.M.20230228 - Default to zero to prevent the error when calling the API
                Addition_MeterNo = Addition_MeterNo.Equals(string.Empty) ? "0" : Addition_MeterNo;
                READINGS_REG3 = READINGS_REG3.Equals(string.Empty) ? "0" : READINGS_REG3;

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(SubmitElectricity + MeterNo + "&READ_DATE=" + newdate + "&READINGS_REG1=" + READINGS_REG1 + "&READING_INPUT_DATE=" + nowDate + "&READING_INPUT_TIME=" + nowTime + "&CONN_NO=" + ConnectionNo + "&READINGS_REG2=" + Addition_MeterNo + "&READINGS_REG3=" + READINGS_REG3);

                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse();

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
                throw new WebException(ex.Message, ex);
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
            return SCode;
        }

        private ActionResult SaveErrorOnCapture(string CONN_NO,string Date, string MeterNo, string msg, string PropertyAddress)
        {
            ErrorLog model = new ErrorLog();

            try
            {
                model.ConnectionNo = CONN_NO;
                model.Date = Convert.ToDateTime(Date);
                model.Department = "Electricity";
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

        //[Authorize(Roles = "Customers")]
        private ActionResult SaveError(string CONN_NO,string Date, string MeterNo, string msg, string PropertyAddress)
        {
            SystemErrorLog model = new SystemErrorLog();

            try
            {
                model.ConnectionNo = CONN_NO;
                model.Date =Convert.ToDateTime(Date);
                model.Department = "Electricity";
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

        public ActionResult ConsumptionHistory()
        {
            return View();
        }


        public JsonResult GetConsumption(String DateFrom, String DateTo, String PODNO, String MeterNo, string token)
        {
            if (!new CaptchaHelper().ValidateCaptcha(token)) Console.WriteLine("Missing token");

            HttpWebResponse response = null;
            JObject json = null;
            List<string> ConsumptionArray = new List<string>();
            List<string> ConsumtionArrayReg1 = new List<string>();
            List<string> ConsumtionArrayReg2 = new List<string>();

            try
            {

                var ElectricityActualHistory = ConfigurationManager.AppSettings[AppSettingKeys.ElectricityConsumptionHistory];

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(ElectricityActualHistory + PODNO + "&METER_NO=" + MeterNo + "&PERIOD_FROM=" + DateFrom + "&PERIOD_TO=" + DateTo);

                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();
                HttpStatusCode statusCode = response.StatusCode;

                int nStatusCode = (int)statusCode;
                if (response != null)
                {

                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    string response_from_server = loResponseStream.ReadToEnd();

                    json = JObject.Parse(response_from_server);
                    if (string.IsNullOrEmpty(json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"].ToString())) return null;
                    var Conc = json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"][0].Count();

                    if (Conc != 0)
                    {
                        var ConsumptionData = json["jdbcGeneralActivityOutput"]["unknownResultset"][0]["row"][0]["column"];

                        var currentReg = "";
                        var firstregister = ConsumptionData[0]["register_no"];
                        string result = firstregister.ToString();
                        for (int i = 0; i < ConsumptionData.Count(); i++)
                        {
                            currentReg = ConsumptionData[i]["register_no"].ToString();

                            if (currentReg.Equals(result))
                            {
                                ConsumtionArrayReg1.Add(ConsumptionData[i].ToString());
                            }
                            else
                            {
                                ConsumtionArrayReg2.Add(ConsumptionData[i].ToString());
                            }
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
            var ConsumptionList1 = ConsumtionArrayReg1;
            var ConsumptionList2 = ConsumtionArrayReg2;

            var js1 = JsonConvert.SerializeObject(ConsumptionList1, _jsonSetting);
            var js2 = JsonConvert.SerializeObject(ConsumptionList2, _jsonSetting);
            return Json(new { reg1 = js1, reg2 = js2 }, JsonRequestBehavior.AllowGet);

        }



        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };


        [HttpGet]
        public JsonResult GetReadingsForcustomer(string ConnectionNo, string MeterNo, string Token)
        {
            dynamic jsonre = null;

            var captchaHelper = new CaptchaHelper();
            if (!captchaHelper.ValidateCaptcha(Token))
            {

                ElectricityReading model = new ElectricityReading();

                var reading = db.ElectricityReadings.OrderByDescending(d => d.DateReceived).FirstOrDefault(x => (x.ConnectionNo == ConnectionNo.Trim() && x.MeterNo == MeterNo.Trim()));

                var jsons = new JavaScriptSerializer().Serialize(reading);

                jsonre = Json(jsons, JsonRequestBehavior.AllowGet);

            }
            return jsonre;
        }


        private JsonResult getLimits()
        {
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
            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
            }
            finally
            {
                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    response_from_server = loResponseStream.ReadToEnd();

                    json = JObject.Parse(response_from_server);
                    int count = json["getLimitsResponse"]["getLimitsResp_Details"].Count();
                }
            }

            return Json(response_from_server, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetReading(ReadingRequest model)
        {
            var captchaHelper = new CaptchaHelper();
            if (!captchaHelper.ValidateCaptcha(model.Token)) Console.WriteLine("Missing token");

            var result = new MeterReadingCore().CheckIfReadingExists(model.ConnectionNo) ? "no" : "yes";

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getNumberOfRegister(NumberOfRegisterRequest model)
        {

            dynamic jsonre = null;

            var captchaHelper = new CaptchaHelper();
            if (captchaHelper.ValidateCaptcha(model.Token)) Console.WriteLine("Missing token");


            var random = new Random();
            string ran = random.Next(0, 2000).ToString();
            var unique = $"{DateTime.Now.Day}{DateTime.Now.Month}{DateTime.Now.Minute}{DateTime.Now.Second}{ran}";

            HttpWebResponse response = null;
            JObject json = null;
            int count = 0;
            try
            {
                var MultiRegister = ConfigurationManager.AppSettings[AppSettingKeys.MultiRegister].ToString();

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(MultiRegister + unique + "&CAN=" + model.CAN
                                                                                                         + "&PROPERTY_ADDRESS=" + model.PropAddress.Trim()
                                                                                                         + "&METER_NO=" + model.MeterNo
                                                                                                         + "&CONN_NO=" + model.PodNo);
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                string messages = ("Exception: " + ex.Message);
            }
            finally
            {
                if (response != null)
                {
                    StreamReader loResponseStream = new StreamReader(response.GetResponseStream(), Encoding.UTF8);

                    string response_from_server = loResponseStream.ReadToEnd();

                    json = JObject.Parse(response_from_server);
                    if (json["Resultsets"].HasValues)
                        count = json["Resultsets"]["ResultSet1"]["Record1"].Distinct().Count();
                }

            }
            jsonre = Json(count, JsonRequestBehavior.AllowGet);


            return jsonre;

        }

        [HttpPost]
        public JsonResult CurrentDailyAvarageElec(ReadingAverageRequest model)
        {
            var captchaHelper = new CaptchaHelper();
            if (!captchaHelper.ValidateCaptcha(model.Token)) Console.WriteLine("Missing token");

            var CurrentDailyAvarageElec = ConfigurationManager.AppSettings[AppSettingKeys.CurrentDailyAvarageElectricity];

            using (HttpClient client = new HttpClient())
            {
                string requestUrl = $"{CurrentDailyAvarageElec}/CurrentDailyAvarageElec?DEPT={model.Department}" +
                                    $"&CONN_NO={model.ConnectionNumber}" +
                                    $"&METERNO={model.MeterNumber}" +
                                    $"&READING={model.Reading}" +
                                    $"&METER_REG=1" +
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


