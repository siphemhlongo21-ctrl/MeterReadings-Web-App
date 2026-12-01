using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class CustomerDetailsModel
    {
        public string AccountNo { get; set; }
        public string PropertyAddress { get; set; }
        public string ReadingDay { get; set; }
        public string MeterNo { get; set; }
        public string ConnectionNo { get; set; }
        public string ReadingType { get; set; }
        public string DaysAllowed { get; set; }

        
        public string Previous_Meter_Reading { get; set; }

        public string Previous_Meter_Reading_Register2 { get; set; }
        public string DateReceived { get; set; }

        public string DIAL_DIGITS { get; set; }
    }

    public class Record1
    {
        public string UNIQUE_ID_NUMBER { get; set; }
        public string CUST_ACC_NO { get; set; }
        public string PROPERTY_ADDRESS { get; set; }
        public string METER_NUMBER { get; set; }
        public string POD_NO { get; set; }
        public string READ_DAY { get; set; }
        public string READ_DATE { get; set; }
        public string CHARGE_TO_DATE { get; set; }
        public string DIAL_DIGITS { get; set; }
        public string DEPOTS { get; set; }
        public string ERROR_ID { get; set; }

    }

    public class ResultSet1
    {
        public List<Record1> Record1 { get; set; }

    }

    public class Resultsets
    {
        public ResultSet1 ResultSet1 { get; set; }

    }

    public class CustomerDetails
    {
        public Resultsets Resultsets { get; set; }

    }



}