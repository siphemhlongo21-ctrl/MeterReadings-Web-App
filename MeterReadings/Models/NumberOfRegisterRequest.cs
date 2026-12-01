using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class NumberOfRegisterRequest
    {
        public string CAN { get; set; }
        public string PropAddress { get; set; }
        public string MeterNo { get; set; }
        public string PodNo { get; set; }
        public string Token { get; set; }
    }
}