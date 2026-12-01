using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class ReadingAverageRequest
    {
        public string Department { get; set; }
        public string ConnectionNumber { get; set; }
        public string MeterNumber { get; set; }
        public string Reading { get; set; }
        public string Token { get; set; }
    }
}