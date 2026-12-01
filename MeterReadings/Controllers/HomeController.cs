using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using MeterReadings.Helpers;
using MeterReadings.Keys;

namespace MeterReadings.Controllers
{
    [HandleError]
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }


        public ActionResult ReadingHistory()
        {
            var username = Session[SessionKeys.UserName];
            var password = Session[SessionKeys.Password];
            return RedirectToAction("CaptureReadings", "CaptureReading", SecureActionLinkExtension.Encrypt(new { username, password }));
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}