using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MeterReadings.Models;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using MeterReadings.DMS;
using MeterReadings.DAL;
using System.Net;
using System.IO;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Web.Script.Serialization;
using RestSharp;
using System.Threading.Tasks;


namespace MeterReadings.Controllers
{
    public class WaterBackOfficeController : Controller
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
        public async Task<ActionResult> WaterBackOffice(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            DateTime toDate;
            DateTime fromDate;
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
                    if (!DateTime.TryParse(txtDateFrom, out  fromDate) ||
                  !DateTime.TryParse(txtDateTo, out  toDate))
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
        public async Task<ActionResult> WaterBackOfficePaged(string txtDateFrom, string txtDateTo, string accountNo, int page = 1, int pageSize = 25) 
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
                var query = db.WaterReadings
                       .AsNoTracking()
                       .Where(x =>
                           x.Date >= fromDate &&
                           x.Date <= toDate );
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
                        x.Water_ID,
                        x.PropertyAddress,
                        x.MeterNo,
                        x.ConnectionNo,
                        x.AccountNo,
                        x.MeterReading,
                        Date = x.Date,
                        DateReceived = x.DateReceived,
                        x.MeterReadingStatus,
                        x.DocumentLink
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
                    //  ViewBag.displayMenu = "Yes";
                    string dateFrom = txtDateFrom;
                    DateTime DateFrom = DateTime.ParseExact(dateFrom, "yyyy-MM-dd", null);
                    string dateTo = txtDateTo;
                    DateTime DateTo = DateTime.ParseExact(dateTo, "yyyy-MM-dd", null);
                    var applications = await db.ErrorLogs.Where(x => x.Department == "Water" && x.Date >= DateFrom && x.Date <= DateTo).OrderByDescending(a => a.ID).ToListAsync();
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                    return View(applications);


                }
                else
                {
                    // ViewBag.displayMenu = "Yes";
                    var applications = db.ErrorLogs.Where(x => x.Department == "Water").OrderByDescending(a => a.ID).ToList();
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
        public async Task<ActionResult> WaterBackOfficeAllApplication(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;
                //  ViewBag.UserName = user.Name;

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
                    var applications = await db.WaterReadings.Where(x => x.Date >= DateFrom && x.Date <= DateTo).ToListAsync();
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                    return View(applications);


                }
                else
                {
                    var applications = await db.WaterReadings.ToListAsync();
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
        public async Task<ActionResult> WaterBackOfficeWithRange(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = User.Identity;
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
                    var applications = await db.WaterReadings.Where(x => x.Validity == "Valid" && x.Date >= DateFrom && x.Date <= DateTo).ToListAsync();
                    ViewBag.DateFrom = txtDateFrom;
                    ViewBag.DateTo = txtDateTo;
                    return View(applications);


                }
                else
                {
                    //Default for current month.
                    var now = DateTime.Now;
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);
                    var startOfNextMonth = startOfMonth.AddMonths(1);

                    var applications = await db.WaterReadings.Where(x => 
                        x.Date >= startOfMonth && 
                        x.Date <= startOfNextMonth && 
                        x.Validity != "Invalid").ToListAsync();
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
        public async Task<ActionResult> UpdateStatus(int ApplicationID)
        {

            string result = "";
            try
            {
                WaterReading waterReadingz = db.WaterReadings.Find(ApplicationID);
                var dockLink = waterReadingz.DocumentLink;
                var filename = waterReadingz.DocumentName;
                if (waterReadingz.MeterReadingStatus == "No Photo" || waterReadingz.MeterReadingStatus == null)
                {
                    result = "No Photo";
                }
                else
                {
                    if (waterReadingz.MeterReadingStatus != "Viewed")
                    {
                        waterReadingz.MeterReadingStatus = "Viewed";
                        db.Entry(waterReadingz).State = EntityState.Modified;
                        await db.SaveChangesAsync();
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


        [Authorize(Roles = "Manager" + "," + "Admin")]
        public ActionResult Error()
        {

            return View();
        }

        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };


        public JsonResult SearchApplicationWater(string q)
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
