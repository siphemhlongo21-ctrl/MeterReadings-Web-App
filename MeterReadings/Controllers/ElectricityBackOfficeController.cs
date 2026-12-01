using MeterReadings.Constants;
using MeterReadings.DAL;
using MeterReadings.DMS;
using MeterReadings.Dtos;
using MeterReadings.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Newtonsoft.Json;
using RestClient;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace MeterReadings.Controllers
{
    public class ElectricityBackOfficeController : Controller
    {
        private MeterReadingsDBEntities db = new MeterReadingsDBEntities();
        private rms_analyticsEntities dbs = new rms_analyticsEntities();
        // GET: BackOffice view and update meter readings pictures
        public Boolean isAdminUser()
        {
            if (User.Identity.IsAuthenticated)
            {

                var UserInfo = Session["UserInfo"].ToString();
                if (UserInfo == "Admin" || UserInfo == "Manager")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public async Task<ActionResult> ElectricityBackOffice(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            DateTime fromDate;
            DateTime toDate;
            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;

                ViewBag.UserName = user.Name;
                ViewBag.displayMenu = "No";

                if (isAdminUser())
                {
                    ViewBag.displayMenu = "Yes";
                }
                else
                {
                    ViewBag.displayMenu = "No";
                }
                if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
                {
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                }
                else
                {
                    if (!DateTime.TryParse(txtDateFrom, out fromDate) ||
                  !DateTime.TryParse(txtDateTo, out toDate))
                    {
                        var now = DateTime.Now;
                        fromDate = new DateTime(now.Year, now.Month, 1);
                        toDate = fromDate.AddMonths(1);
                    }
                    ViewBag.DateFrom = fromDate.ToString("yyyy-MM-dd");
                    ViewBag.DateTo = toDate.ToString("yyyy-MM-dd");
                }
            }
            else
            {
                ViewBag.UserName = "Not Logged IN";
            }
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> ElectricityBackOfficePaged(string txtDateFrom, string txtDateTo, string accountNo, int page = 1, int pageSize = 10)
        {
            DateTime fromDate;
            DateTime toDate;
            try
            {
                if (!DateTime.TryParse(txtDateFrom, out fromDate) ||
               !DateTime.TryParse(txtDateTo, out toDate))
                {
                    var now = DateTime.Now;
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1);
                }
                var query = db.ElectricityReadings
                       .AsNoTracking()
                       .Where(x =>
                           x.Date >= fromDate &&
                           x.Date <= toDate &&
                           (x.CDA_Register1 == "Higher" || x.CDA_Register1 == "Lower"));
                if (!string.IsNullOrEmpty(accountNo))
                {
                    query = query
                    .AsNoTracking()
                    .Where(x => x.AccountNo == accountNo);
                }

                var totalRecords = await query.CountAsync();

                var data = await query
                    .OrderByDescending(x => x.DateReceived)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new
                    {
                        x.Electricity_ID,
                        x.PropertyAddress,
                        x.MeterNo,
                        x.ConnectionNo,
                        x.AccountNo,
                        x.MeterReading,
                        x.Addition_MeterReading,
                        Date = x.Date,
                        DateReceived = x.DateReceived,
                        x.MeterReadingStatus,
                        x.MeterReadingAdditionalStatus,
                        x.DocumentLink,
                        x.AdditionalDocumentLink
                    }).ToListAsync();

                return Json(new
                {
                    data,
                    totalRecords,
                    page,
                    pageSize
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public async Task<ActionResult> ErrorLog(string txtDateFrom, string txtDateTo, string actionBtn)
        {



            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;

                ViewBag.UserName = user.Name;

                ViewBag.displayMenu = "No";

                if (isAdminUser())
                {
                    ViewBag.displayMenu = "Yes";
                }
                else
                {
                    ViewBag.displayMenu = "No";
                }


                if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
                {
                    //   ViewBag.displayMenu = "Yes";
                    string dateFrom = txtDateFrom;
                    DateTime DateFrom = DateTime.ParseExact(dateFrom, "yyyy-MM-dd", null);
                    string dateTo = txtDateTo;
                    DateTime DateTo = DateTime.ParseExact(dateTo, "yyyy-MM-dd", null);
                    var applications = await db.ErrorLogs.Where(x => x.Department == DepartmentConstats.ElectricityDepartment && x.Date >= DateFrom && x.Date <= DateTo).OrderByDescending(a => a.ID).ToListAsync();
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                    return View(applications);


                }
                else
                {
                    var applications = await db.ErrorLogs.Where(x => x.Date.Value.Year == DateTime.Now.Year && x.Date.Value.Month == DateTime.Now.Month && x.Department == DepartmentConstats.ElectricityDepartment).OrderByDescending(a => a.ID).ToListAsync();
                    return View(applications);
                }
            }
            else
            {
                ViewBag.UserName = "Not Logged IN";
            }
            return View();





        }
        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public async Task<ActionResult> ElectricityBackOfficeAllApplication(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            DateTime fromDate;
            DateTime toDate;
            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;

                ViewBag.UserName = user.Name;
                ViewBag.displayMenu = "No";

                if (isAdminUser())
                {
                    ViewBag.displayMenu = "Yes";
                }
                else
                {
                    ViewBag.displayMenu = "No";
                }
                if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
                {
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                }
                else
                {
                    if (!DateTime.TryParse(txtDateFrom, out fromDate) ||
                  !DateTime.TryParse(txtDateTo, out toDate))
                    {
                        var now = DateTime.Now;
                        fromDate = new DateTime(now.Year, now.Month, 1);
                        toDate = fromDate.AddMonths(1);
                    }
                    ViewBag.DateFrom = fromDate.ToString("yyyy-MM-dd");
                    ViewBag.DateTo = toDate.ToString("yyyy-MM-dd");
                }
            }
            else
            {
                ViewBag.UserName = "Not Logged IN";
            }
            return View();

        }

        [HttpGet]
        public async Task<ActionResult> BackOfficePaged(string txtDateFrom, string txtDateTo, string accountNo, int page = 1, int pageSize = 25)
        {
            DateTime fromDate;
            DateTime toDate;
            try
            {
                if (!DateTime.TryParse(txtDateFrom, out fromDate) ||
               !DateTime.TryParse(txtDateTo, out toDate))
                {
                    var now = DateTime.Now;
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1);
                }
                List<MeterReadingDto> meterReadings = new List<MeterReadingDto>();
                meterReadings.AddRange(
                    await db.ElectricityReadings
                    .OrderByDescending(e => e.DateReceived)
                    .Select(x => new MeterReadingDto
                    {
                        ReadingId = x.Electricity_ID,
                        AccountNumber = x.AccountNo,
                        PropertyAddress = x.PropertyAddress,
                        ReadingDay = x.ReadingDay,
                        MeterNo = x.MeterNo,
                        ConnectionNo = x.ConnectionNo,
                        MeterReading = x.MeterReading,
                        Date = x.Date,
                        Time = x.Time,
                        IsRegister = x.IsRegister,
                        Addition_MeterReading = x.Addition_MeterReading,
                        CustomerName = x.CustomerName,
                        DateReceived = x.DateReceived,
                        MeterReadingStatus = x.MeterReadingStatus,
                        DocumentLink = x.DocumentLink,
                        DocumentName = x.DocumentName,
                        IsDeleted = x.isDeleted,
                        AdditionalDocumentLink = x.AdditionalDocumentLink,
                        RMSDecision = x.RMSDecision,
                        MeterReadingAdditionalStatus = x.MeterReadingAdditionalStatus,
                        ErrorMessage = x.ErrorMessage,
                        CDA_Register1 = x.CDA_Register1,
                        CDA_Register2 = x.CDA_Register2,
                        Previous_Meter_Reading_Date = x.Previous_Meter_Reading_Date,
                        PreviousAdditionMeterReading = x.Previous_Addition_MeterReading,
                        PreviousMeterReading = x.Previous_Meter_Reading
                    }).ToListAsync()
                );
                //Add Water Readings
                meterReadings.AddRange(
                    await db.WaterReadings
                    .AsNoTracking()
                    .OrderByDescending(e => e.DateReceived)
                    .Select(x => new MeterReadingDto
                    {
                        ReadingId = x.Water_ID,
                        AccountNumber = x.AccountNo,
                        PropertyAddress = x.PropertyAddress,
                        ReadingDay = x.ReadingDay,
                        MeterNo = x.MeterNo,
                        ConnectionNo = x.ConnectionNo,
                        MeterReading = x.MeterReading.ToString(),
                        Date = x.Date,
                        Time = x.Time,
                        IsRegister = null,
                        Addition_MeterReading = null,
                        CustomerName = x.CustomerName,
                        DateReceived = x.DateReceived,
                        MeterReadingStatus = x.MeterReadingStatus,
                        DocumentLink = x.DocumentLink,
                        DocumentName = x.DocumentName,
                        IsDeleted = x.isDeleted,
                        AdditionalDocumentLink = null,
                        RMSDecision = null,
                        MeterReadingAdditionalStatus = null,
                        ErrorMessage = x.ErrorMessage
                    }).ToListAsync()
                );

                meterReadings = meterReadings.Where(x =>
                    x.Date >= fromDate &&
                    x.Date <= toDate).ToList();

                //var query = db.ElectricityReadings
                //       .AsNoTracking()
                //       .Where(x =>
                //           x.Date >= fromDate &&
                //           x.Date <= toDate);
                //Add Water Readings

                if (!string.IsNullOrEmpty(accountNo))
                {
                    meterReadings = meterReadings
                    .Where(x => x.AccountNumber == accountNo).ToList();
                }

                var totalRecords =  meterReadings.Count();

                //var data = await query
                //    .OrderByDescending(x => x.DateReceived)
                //    .Skip((page - 1) * pageSize)
                //    .Take(pageSize)
                //    .Select(x => new
                //    {
                //        x.Electricity_ID,
                //        x.PropertyAddress,
                //        x.MeterNo,
                //        x.ConnectionNo,
                //        x.AccountNo,
                //        x.MeterReading,
                //        x.Addition_MeterReading,
                //        Date = x.Date,
                //        DateReceived = x.DateReceived,
                //        x.MeterReadingStatus,
                //        x.MeterReadingAdditionalStatus,
                //        x.DocumentLink,
                //        x.AdditionalDocumentLink
                //    }).ToListAsync();

                return Json(new
                {
                    meterReadings,
                    totalRecords,
                    page,
                    pageSize
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public async Task<ActionResult> ElectricityBackOfficeWithRange(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;
                ViewBag.UserName = user.Name;

                ViewBag.displayMenu = "No";

                if (isAdminUser())
                {
                    ViewBag.displayMenu = "Yes";
                }
                else
                {
                    ViewBag.displayMenu = "No";
                }

                if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
                {
                    string dateFrom = txtDateFrom;
                    DateTime DateFrom = DateTime.ParseExact(dateFrom, "yyyy-MM-dd", null);
                    string dateTo = txtDateTo;
                    DateTime DateTo = DateTime.ParseExact(dateTo, "yyyy-MM-dd", null);
                    var applications = await db.ElectricityReadings.Where(x => x.Validity == "Valid" && x.Date >= DateFrom && x.Date <= DateTo).OrderByDescending(a => a.Electricity_ID).ToListAsync();
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                    return View(applications);


                }
                else
                {
                    var now = DateTime.Now;
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);
                    var startOfNextMonth = startOfMonth.AddMonths(1);

                    var applications = await db.ElectricityReadings
                        .Where(x =>
                            x.Date >= startOfMonth &&
                            x.Date < startOfNextMonth &&
                            (x.CDA_Register1 != "Higher" || x.CDA_Register1 != "Lower"))
                        .OrderByDescending(a => a.Electricity_ID)
                        .ToListAsync();

                    return View(applications);
                }
            }
            else
            {
                ViewBag.Name = "Not Logged IN";
            }
            return View();

        }
        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public ActionResult UpdateStatus(int ApplicationID)
        {


            string result = "";

            try
            {
                ElectricityReading ElectricityReadingz = db.ElectricityReadings.Find(ApplicationID);
                var dockLink = ElectricityReadingz.DocumentLink;
                var filename = ElectricityReadingz.DocumentName;
                if (ElectricityReadingz.MeterReadingStatus == "No Photo" || ElectricityReadingz.MeterReadingStatus == null)
                {
                    result = "No Photo";
                }
                else
                {
                    if (ElectricityReadingz.MeterReadingStatus != "Viewed")
                    {
                        ElectricityReadingz.MeterReadingStatus = "Viewed";
                        db.Entry(ElectricityReadingz).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    result = "Success";

                }
            }
            catch (Exception ex)
            {

                var exx = ex.Message;
                return RedirectToAction("Login", "Account");
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public ActionResult UpdateStatusAdditional(int ApplicationID)
        {


            string result = "";
            // var delete = Session["kk"].ToString();
            try
            {
                ElectricityReading ElectricityReadingz = db.ElectricityReadings.Find(ApplicationID);
                var dockLink = ElectricityReadingz.DocumentLink;
                var filename = ElectricityReadingz.DocumentName;
                if (ElectricityReadingz.MeterReadingAdditionalStatus == "No Photo" || ElectricityReadingz.MeterReadingAdditionalStatus == null)
                {
                    result = "No Photo";
                }
                else
                {
                    if (ElectricityReadingz.MeterReadingAdditionalStatus != "Viewed")
                    {
                        ElectricityReadingz.MeterReadingAdditionalStatus = "Viewed";
                        db.Entry(ElectricityReadingz).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    result = "Success";

                }
            }
            catch (Exception ex)
            {

                var exx = ex.Message;
                result = "Error";
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [Authorize(Roles = "Manager" + "," + "Admin" + "," + "Employee")]
        public ActionResult Error()
        {
            return View();
        }


        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };

        public JsonResult SearchApplicationElectricity(string q)
        {
            var baseURL = "http://10.10.7.14:55992";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);

            var Returnedjson = "";
            //var passingParam = "";

            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var client = new RestSharp.RestClient(baseURL);

            var request = new RestRequest(paramz, Method.GET);
            request.RequestFormat = DataFormat.Json;
            var response = client.Execute(request);
            var status = response.StatusCode;
            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                Returnedjson = response.Content;
            }

            var jsonre = Json(Returnedjson, JsonRequestBehavior.AllowGet);

            return (jsonre);
        }



    }



}

