using MeterReadings.Constants;
using MeterReadings.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace MeterReadings.Controllers
{
    public class MeterReadingBackOfficeController : Controller
    {
        public Boolean IsAdminUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                var UserInfo = Session[SessionConstants.UserInfo].ToString();
                return (UserInfo == RoleConstants.Admin || UserInfo == RoleConstants.Manager);
            }
            return false;
        }
        // GET: MeterReadingBackOffice
        public ActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        public async Task<ActionResult> ElectricityReadings(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            var user = User.Identity;
            DateTime fromDate;
            DateTime toDate;
            ViewBag.UserName = user.Name;
            ViewBag.displayMenu = IsAdminUser() ? "Yes" : "No";

            if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
            {
                ViewBag.DateFrom = txtDateFrom;
                ViewBag.DateTo = txtDateTo;
            }
            else
            {
                if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                {
                    var now = DateTime.Now;
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1);
                }
                ViewBag.DateFrom = fromDate.ToString("yyyy-MM-dd");
                ViewBag.DateTo = toDate.ToString("yyyy-MM-dd");
            }
            return View();
        }
        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        public async Task<ActionResult> WaterReadings(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            var user = User.Identity;
            DateTime fromDate;
            DateTime toDate;
            ViewBag.UserName = user.Name;
            ViewBag.displayMenu = IsAdminUser() ? "Yes" : "No";

            if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
            {
                ViewBag.DateFrom = txtDateFrom;
                ViewBag.DateTo = txtDateTo;
            }
            else
            {
                if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                {
                    var now = DateTime.Now;
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1);
                }
                ViewBag.DateFrom = fromDate.ToString("yyyy-MM-dd");
                ViewBag.DateTo = toDate.ToString("yyyy-MM-dd");
            }
            return View();
        }

        /// <summary>
        /// Retrieves a paginated list of electricity meter readings for the specified date range and account number.
        /// </summary>
        /// <remarks>Only users with Manager, Admin, or Employee roles are authorized to access this
        /// method. The returned readings are ordered by the date received in descending order. If the date parameters
        /// are invalid, the method defaults to the current month's readings.</remarks>
        /// <param name="txtDateFrom">The start date of the range to filter electricity readings, in a valid date string format. If not valid,
        /// defaults to the first day of the current month.</param>
        /// <param name="txtDateTo">The end date of the range to filter electricity readings, in a valid date string format. If not valid,
        /// defaults to the first day of the next month.</param>
        /// <param name="accountNo">The account number to filter readings by. If null or empty, readings for all accounts within the date range
        /// are returned.</param>
        /// <param name="page">The page number of results to retrieve. Must be greater than zero. Defaults to 1.</param>
        /// <param name="pageSize">The number of readings to include per page. Must be greater than zero. Defaults to 10.</param>
        /// <returns>An ActionResult containing a JSON object with the paginated list of electricity readings, total record
        /// count, current page, and page size.</returns>
        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        [HttpGet]
        public async Task<ActionResult> GetElectricityReadings(string txtDateFrom, string txtDateTo, string accountNo, int page = 1, int pageSize = 10)
        {
            DateTime fromDate;
            DateTime toDate;
            try
            {
                using (MeterReadingsDBEntities readingDbContext = new MeterReadingsDBEntities())
                {
                    if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                    {
                        var now = DateTime.Now;
                        fromDate = new DateTime(now.Year, now.Month, 1);
                        toDate = fromDate.AddMonths(1);
                    }
                    var query = readingDbContext.ElectricityReadings
                           .AsNoTracking()
                           .Where(x =>
                               x.Date >= fromDate &&
                               x.Date <= toDate).Distinct();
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrieves a paginated list of water meter readings filtered by date range and account number.
        /// </summary>
        /// <remarks>Only users with Manager, Admin, or Employee roles are authorized to access this
        /// method. The returned data is ordered by the date received in descending order.</remarks>
        /// <param name="txtDateFrom">The start date of the range to filter water readings. If not a valid date, the method defaults to the first
        /// day of the current month.</param>
        /// <param name="txtDateTo">The end date of the range to filter water readings. If not a valid date, the method defaults to the first
        /// day of the next month.</param>
        /// <param name="accountNo">The account number to filter water readings. If null or empty, readings for all accounts within the date
        /// range are returned.</param>
        /// <param name="page">The page number of results to retrieve. Must be greater than zero. Defaults to 1.</param>
        /// <param name="pageSize">The number of records per page. Must be greater than zero. Defaults to 10.</param>
        /// <returns>An ActionResult containing a JSON object with the filtered water readings, total record count, current page,
        /// and page size.</returns>
        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        [HttpGet]
        public async Task<ActionResult> GetWaterReadings(string txtDateFrom, string txtDateTo, string accountNo, int page = 1, int pageSize = 10)
        {
            DateTime fromDate;
            DateTime toDate;
            try
            {
                using (MeterReadingsDBEntities readingDbContext = new MeterReadingsDBEntities())
                {
                    if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                    {
                        var now = DateTime.Now;
                        fromDate = new DateTime(now.Year, now.Month, 1);
                        toDate = fromDate.AddMonths(1);
                    }
                    var query = readingDbContext.WaterReadings
                           .AsNoTracking()
                           .Where(x =>
                               x.Date >= fromDate &&
                               x.Date <= toDate).Distinct();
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        public async Task<JsonResult> UpdateStatus(int id, string type)
        {
            try
            {
                using (MeterReadingsDBEntities readingDbContext = new MeterReadingsDBEntities())
                {
                    if (type == ReadTypeConstants.Electricity)
                    {
                        var reading = await readingDbContext.ElectricityReadings.FindAsync(id);
                        if (reading != null)
                        {
                            reading.MeterReadingStatus = "Viewed";
                            reading.MeterReadingAdditionalStatus = "Viewed";
                            await readingDbContext.SaveChangesAsync();
                            return Json(new { success = true });
                        }
                    }
                    else if (type == ReadTypeConstants.Water)
                    {
                        var reading = await readingDbContext.WaterReadings.FindAsync(id);
                        if (reading != null)
                        {
                            reading.MeterReadingStatus = "Viewed";
                            await readingDbContext.SaveChangesAsync();
                            return Json(new { success = true });
                        }
                    }
                }
                return Json(new { success = false, message = "Reading not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        public async Task<ActionResult> ErrorLog(string txtDateFrom, string txtDateTo, string actionBtn)
        {
            var user = User.Identity;
            DateTime fromDate;
            DateTime toDate;
            ViewBag.UserName = user.Name;
            ViewBag.displayMenu = IsAdminUser() ? "Yes" : "No";

            if (actionBtn == "submit" && txtDateFrom != null && txtDateTo != null)
            {
                ViewBag.DateFrom = txtDateFrom;
                ViewBag.DateTo = txtDateTo;
            }
            else
            {
                if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                {
                    var now = DateTime.Now;
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1);
                }
                ViewBag.DateFrom = fromDate.ToString("yyyy-MM-dd");
                ViewBag.DateTo = toDate.ToString("yyyy-MM-dd");
            }
            return View();
        }

        [Authorize(Roles = RoleConstants.Manager + "," + RoleConstants.Admin + "," + RoleConstants.Employee)]
        [HttpGet]
        public async Task<ActionResult> GetErrorLogs(string txtDateFrom, string txtDateTo,string meterNo, int page = 1, int pageSize = 10)
        {
            DateTime fromDate;
            DateTime toDate;
            try
            {
                using (MeterReadingsDBEntities readingDbContext = new MeterReadingsDBEntities())
                {
                    if (!DateTime.TryParse(txtDateFrom, out fromDate) || !DateTime.TryParse(txtDateTo, out toDate))
                    {
                        var now = DateTime.Now;
                        fromDate = new DateTime(now.Year, now.Month, 1);
                        toDate = fromDate.AddMonths(1);
                    }
                    var query = readingDbContext.ErrorLogs
                           .AsNoTracking()
                           .Where(x =>
                               x.Date >= fromDate &&
                               x.Date <= toDate).Distinct();
                    if (!string.IsNullOrEmpty(meterNo))
                    {
                        query = query
                        .AsNoTracking()
                        .Where(x => x.MeterNo == meterNo);
                    }
                        var totalRecords = await query.CountAsync();
                    var data = await query
                        .OrderByDescending(x => x.Date)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .Select(x => new
                        {
                            x.Department,
                            x.PropertyAddress,
                            x.ConnectionNo,
                            x.MeterNo,
                            x.ErrorMessage,
                            x.Date
                        }).ToListAsync();
                    return Json(new
                    {
                        data,
                        totalRecords,
                        page,
                        pageSize
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}