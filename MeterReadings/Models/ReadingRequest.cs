using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class ReadingRequest
    {
        public string ReadingDay { get; set; }
        public string ConnectionNo { get; set; }
        public string Token { get; set; }
    }
}