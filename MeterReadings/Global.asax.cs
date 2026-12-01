using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace MeterReadings
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }


        protected void Application_Error()
        {
            Exception exception = Server.GetLastError();
            //if (exception != null && !exception.Message.Contains("The provided anti-forgery token was meant for a different claims-based user than the current user."))
            //{


            //    MeterReadings.Models.MessageServices MessageServices = new MeterReadings.Models.MessageServices();
            //    MeterReadings.Models.MessageServices.SendEmail("Meter Reading Unhandled Exception", exception.ToString(), "", "Application Error", null);
            //}
            Server.ClearError();
            Response.Redirect("~/Error/CustomErrorPage");
            HttpContext httpContext = HttpContext.Current;
            if (httpContext != null)
            {
                RequestContext requestContext = ((MvcHandler)httpContext.CurrentHandler).RequestContext;

                {
                    //httpContext.Response.Redirect("~/ErrorPage/Error");
                }

            }
        }

    }
}