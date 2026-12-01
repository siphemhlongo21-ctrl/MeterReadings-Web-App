using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileWatcherWinService.Models;

namespace FileWatcherWinService.BL
{
    class UpdateRMSStatus
    {
        public void UpdateStatus(ElectricityReading model)
        {
            using (MeterReadingsDBEntities db = new MeterReadingsDBEntities())
            {
                var app =db.ElectricityReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == model.ConnectionNo && x.MeterNo == model.MeterNo && x.Date == model.Date && x.AccountNo == model.AccountNo&& x.MeterNo ==model.MeterNo && x.MeterReading == model.MeterReading));


                app.RMSDecision = model.RMSDecision;
       

                db.SaveChanges();
            }
        }

        public void UpdateStatusWater(WaterReading model)
        {
            using (MeterReadingsDBEntities db = new MeterReadingsDBEntities())
            {
                var app = db.WaterReadings.ToList().FirstOrDefault(x => (x.ConnectionNo == model.ConnectionNo && x.MeterNo == model.MeterNo && x.Date == model.Date && x.AccountNo == model.AccountNo && x.MeterNo == model.MeterNo && x.MeterReading == model.MeterReading));


                app.RMSDecision = model.RMSDecision;
                

                db.SaveChanges();
            }
        }
    }
}
