using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Dtos
{
    public class MeterReadingDto
    {
        public int ReadingId { get; set; }
        public string AccountNumber { get; set; }
        public string PropertyAddress { get; set; }
        public string ReadingDay { get; set; }
        public string MeterNo { get; set; }
        public string ConnectionNo { get; set; }
        public string MeterReading { get; set; }
        public DateTime? Date { get; set; }
        public byte[] Time { get; set; }
        public string IsRegister { get; set; }
        public string Addition_MeterReading { get; set; }
        public string CustomerName { get; set; }
        public DateTime? DateReceived { get; set; }
        public string MeterReadingStatus { get; set; }
        public string DocumentLink { get; set; }
        public string DocumentName { get; set; }
        public string IsDeleted { get; set; }
        public string AdditionalDocumentLink { get; set; }
        public string RMSDecision { get; set; }
        public string MeterReadingAdditionalStatus { get; set; }
        public string ErrorMessage { get; set; }
        public string CDA_Register1 { get; set; }
        public string CDA_Register2 { get; set; }
        public DateTime? Previous_Meter_Reading_Date { get; set; }
        public string PreviousAdditionMeterReading { get; set; }
        public string PreviousMeterReading { get; set; }
    }
}