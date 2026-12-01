using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace MeterReadings.Models
{
    public class LoginResponseModel
    {
        public LoginResponse LoginResponse { get; set; }

    }

    public class LoginResponse
    {
        public string ResultCode { get; set; }
        public string ResultMsg { get; set; }

    }

}