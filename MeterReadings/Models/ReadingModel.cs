using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class ReadingModel
    {

   
        public WaterReading WaterReadings { get; set; }
        public ElectricityReading ElectricityReadings { get; set; }
    }

}