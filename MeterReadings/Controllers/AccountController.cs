using MeterReadings.Constants;
using MeterReadings.Helpers;
using MeterReadings.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestClient;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Xml.Serialization;

namespace MeterReadings.Controllers
{
    [Authorize]
    [HandleError]
    public class AccountController : Controller
    {

        private MeterReadingsDBEntities db = new MeterReadingsDBEntities();
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        ApplicationDbContext context;


        public AccountController()
        {
            context = new ApplicationDbContext();
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            Session["UserName"] = model.UserName;
            if (!ModelState.IsValid)
                return View(model);
            try
            {
                var client = new HttpClient();
                string adBaseUrl = ConfigurationManager.AppSettings["ADLogin"];
                var request = new HttpRequestMessage(HttpMethod.Get, $"{adBaseUrl}{model.UserName}&Password={model.Password}");
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                Console.WriteLine();

                var adResponse = JsonConvert.DeserializeObject<LoginResponseModel>(await response.Content.ReadAsStringAsync());
                var AccessGranted = adResponse.LoginResponse.ResultMsg;
                if (AccessGranted.Equals("Employee exists in Active Directory"))
                {
                    var user = await UserManager.FindByNameAsync(model.UserName);

                    if (user == null)
                    {
                        ModelState.AddModelError("", "Access denied! Please contact your administrator or try again.");
                        return View(model);
                    }
                    string defaultPassword = ConfigurationManager.AppSettings["ApplicationPassword"];
                    var result = await SignInManager.PasswordSignInAsync(model.UserName, defaultPassword, model.RememberMe, shouldLockout: false);

                    switch (result)
                    {
                        case SignInStatus.Success:
                            {
                                string department = user.Department;
                                Session[SessionConstants.UserInfo] = user.Position;
                                Session[SessionConstants.Department] = user.Department;

                                if (!string.IsNullOrEmpty(returnUrl))
                                    return RedirectToLocal(returnUrl);
                                else
                                {
                                    if (department.Equals(DepartmentConstats.WaterDepartment))
                                        return RedirectToAction("WaterReadings", "MeterReadingBackOffice");
                                    else if (department.Equals(DepartmentConstats.ElectricityDepartment))
                                        return RedirectToAction("ElectricityReadings", "MeterReadingBackOffice");
                                    return RedirectToAction("Index", "Home");
                                }
                            }
                        case SignInStatus.LockedOut:
                            {
                                return View("Lockout");
                            }
                        case SignInStatus.Failure:
                        default:
                            ModelState.AddModelError("", "Invalid login attempt");
                            return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login attempt.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Something happen while processing");
                return View(model);
            }
        }

        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes. 
            // If a user enters incorrect codes for a specified amount of time then the user account 
            // will be locked out for a specified amount of time. 
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "Invalid code.");
                    return View(model);
            }
        }
        [HttpPost]
        [Authorize(Roles = "Manager" + "," + "Admin")]
        public ActionResult PostData(string ID)
        {
            AspNetUser team = db.AspNetUsers.Find(ID);
            db.AspNetUsers.Remove(team);
            db.SaveChanges();

            return Json("Successfully deleted");
        }

        //
        // GET: /Account/Register
        [Authorize(Roles = "Manager" + "," + "Admin")]
        public async Task<ActionResult> Register()
        {
            ViewBag.GetDepartment = Session[SessionConstants.Department]?.ToString();
            var department = Session[SessionConstants.Department].ToString();
            if (Session["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = "UserTaken";
                Session["ErrorMessage"] = null;
            }

            var applications = User.IsInRole("Admin") ? await db.AspNetUsers.Where(x => x.Position != "Admin").ToListAsync() :
                 await db.AspNetUsers.Where(x => x.Department == department && x.Position != "Admin").ToListAsync();
            var departments = new List<SelectListItem>
    {
        new SelectListItem { Text = DepartmentConstats.WaterDepartment, Value = DepartmentConstats.WaterDepartment},
        new SelectListItem { Text =DepartmentConstats.ElectricityDepartment, Value = DepartmentConstats.ElectricityDepartment }
    };
            ViewBag.Department = new SelectList(departments, "Value", "Text");
            ViewBag.displayMenu = "Yes";
            var user = User.Identity;
            ViewBag.UserName = user.Name;
            ViewBag.Name = new SelectList(await context.Roles.Where(u => !u.Name.Contains("Admin"))
                                           .ToListAsync(), "Name", "Name");
            return View(applications);
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        [HandleError]

        [Authorize(Roles = "Manager" + "," + "Admin")]

        public async Task<ActionResult> Register(RegisterViewModel model, string Id, string action, string UserRoles, string Department)
        {

            var password = ConfigurationManager.AppSettings["ApplicationPassword"].ToString();


            if (action == "Create")
            {
                var department = Department;
                if (ModelState.IsValid)
                {
                    var user = new ApplicationUser { UserName = model.UserName, Email = model.Email, LastName = model.LastName, ServiceNo = model.ServiceNo, FirstName = model.FirstName, PhoneNumber = model.PhoneNumber, Department = department, Position = model.UserRoles };
                    var result = await UserManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {
                        await this.UserManager.AddToRoleAsync(user.Id, model.UserRoles);
                        Session["ErrorMessage"] = null;

                        return RedirectToAction("Register");
                    }
                    ViewBag.Name = new SelectList(context.Roles.Where(u => !u.Name.Contains("Admin"))
                                             .ToList(), "Name", "Name");
                    var departments = new List<SelectListItem>
    {
        new SelectListItem { Text = DepartmentConstats.WaterDepartment, Value = DepartmentConstats.WaterDepartment},
        new SelectListItem { Text =DepartmentConstats.ElectricityDepartment, Value = DepartmentConstats.ElectricityDepartment }
    };
                    ViewBag.Department = new SelectList(departments, "Value", "Text");
                    AddErrors(result);

                    if (result.Errors != null)
                    {
                        foreach (String error in result.Errors)
                        {
                            ModelState.AddModelError("", error);
                            Session["ErrorMessage"] = error;

                        }

                    }

                    return RedirectToAction("Register");
                }

                // If we got this far, something failed, redisplay form
                // return View(model);
                return RedirectToAction("Register");
            }


            else if (action == "Update")
            {
                AspNetUser team = db.AspNetUsers.Find(Id);
                team.FirstName = model.FirstName;
                team.LastName = model.LastName;
                team.UserName = model.UserName;
                team.Email = model.Email;
                team.ServiceNo = model.ServiceNo;
                team.Position = UserRoles;
                team.PhoneNumber = model.PhoneNumber;
                db.Entry(team).State = EntityState.Modified;
                db.SaveChanges();

                var NewRoleID = db.AspNetRoles.SingleOrDefault(r => r.Name == UserRoles).Id;
                var RoleID = db.AspNetUserRoles.SingleOrDefault(r => r.UserId == Id).RoleId;
                AspNetUserRole ASPUserRoles = db.AspNetUserRoles.SingleOrDefault(r => r.UserId == Id);


                ASPUserRoles.RoleId = NewRoleID;
                db.Entry(ASPUserRoles).State = EntityState.Modified;
                db.SaveChanges();


                return RedirectToAction("Register");
            }
            else
            {
                return RedirectToAction("Register");
            }
        }

        //
        // GET: /Account/ConfirmEmail
        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var result = await UserManager.ConfirmEmailAsync(userId, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(model.Email);
                if (user == null || !(await UserManager.IsEmailConfirmedAsync(user.Id)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return View("ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                // string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                // var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);		
                // await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                // return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPassword
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await UserManager.FindByNameAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            AddErrors(result);
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });
                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = loginInfo.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        [HttpPost]

        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "Account");
        }



        public ActionResult YourAction()
        {
            // ...
            var eServicesLogin = ConfigurationManager.AppSettings["eServicesLogin"].ToString();

            return Json(new { url = eServicesLogin });
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }

        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            var username = Session["UserName"].ToString();

            var UserInfo = db.AspNetUsers.SingleOrDefault(r => r.UserName == username).Position;
            var department = db.AspNetUsers.SingleOrDefault(r => r.UserName == username).Department;
            Session["Department"] = department;
            Session["UserInfo"] = UserInfo;
            string Department = Session["Department"].ToString();

            switch (Department)
            {
                case DepartmentConstats.WaterDepartment:
                    return RedirectToAction("WaterReadings", "MeterReadingBackOffice");
                case DepartmentConstats.ElectricityDepartment:
                    return RedirectToAction("ElectricityReadings", "MeterReadingBackOffice");
                case "null":
                    return RedirectToAction("Login", "Account");
            }
            return RedirectToAction("Login", "Account");
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion


        public JsonResult LoginWithServiceNumber(string q)
        {
            var LoginWithServiceNumber = ConfigurationManager.AppSettings["LoginWithServiceNumber"].ToString();

            var baseURL = LoginWithServiceNumber;

            //  var descrpt = AESEncrytDecry.DecryptStringAES(q);
            //  var base64EncodedBytes = System.Convert.FromBase64String(descrpt);

            var Returnedjson = "";
            var passingParam = q;

            dynamic data = "";
            // var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var client = new RestSharp.RestClient(baseURL);
            var request = new RestRequest(passingParam, Method.GET);
            request.RequestFormat = DataFormat.Json;
            var response = client.Execute(request);
            var status = response.StatusCode;
            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                Returnedjson = response.Content;
                //dynamic api = JObject.Parse(Returnedjson.Replace(")", ""));
                //data = api;
            }
            var JsonData = data;

            JavaScriptSerializer jsJson = new JavaScriptSerializer() { MaxJsonLength = Int32.MaxValue };
            var j = jsJson.Serialize(JsonData);

            //var js = JsonConvert.SerializeObject(JsonData, _jsonSetting);

            var jResults = Json(j, JsonRequestBehavior.AllowGet);

            var jsonre = Json(Returnedjson, JsonRequestBehavior.AllowGet);

            return (jsonre);
        }
        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };

        public class JSONNetResult : ActionResult
        {
            private readonly JObject _data;
            public JSONNetResult(JObject data)
            {
                _data = data;
            }

            public override void ExecuteResult(ControllerContext context)
            {
                var response = context.HttpContext.Response;
                response.ContentType = "application/json";
                response.Write(_data.ToString(Newtonsoft.Json.Formatting.None));
            }

        }
    }
}