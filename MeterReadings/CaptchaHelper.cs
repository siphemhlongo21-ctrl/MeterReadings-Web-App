using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net;

namespace C8.Whisperer.Mvc.Helpers
{
    public class CaptchaHelper
    {
        public bool ValidateCaptcha(string response)
        {
            var success = false;
            try
            {
                using (var webClient = new WebClient())
                {
                    var validateString = string.Format(
                        "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}",
                       "6LdlqjooAAAAACudHC91xlvD7NDaRSHR81K26-ft",
                       response);

                    var json = webClient.DownloadString(validateString);
                    dynamic result = JObject.Parse(json);
                    

                    if (result.success == "true")
                    {
                        success = true;
                    }
                }
            }
            catch (Exception)
            {
                success = false;
            }

            return success;
        }
    }
}