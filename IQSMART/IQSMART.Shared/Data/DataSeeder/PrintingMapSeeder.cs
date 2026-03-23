using IQSMART.Shared.Data.GeneralSettingsMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.DataSeeder
{
    public static class PrintingMapSeeder
    {
        public static List<PrintingMap> GetDefaultPrintingMaps()
        {
            int slNo = 1;
            return new List<PrintingMap>
            {

                 new PrintingMap { Id = 1, SlNo = slNo++,ScreenCode=92, ScreenName="Labour GRN",TemplateName = "Standard", ReportName = "LabourGRN.frx", IsDefault = true },
                 new PrintingMap { Id = 2, SlNo = slNo++,ScreenCode=93, ScreenName="Labour SCN",TemplateName = "Standard", ReportName = "LabourSCN.frx", IsDefault = true},

                 new PrintingMap { Id = 3, SlNo = slNo++,ScreenCode=94, ScreenName="Labour Delivery Challan",TemplateName = "Standard", ReportName = "LabDC.frx", IsDefault = true},
                 new PrintingMap { Id = 4, SlNo = slNo++,ScreenCode=95, ScreenName="Labour Invoice",TemplateName = "Standard", ReportName = "LabInvoice.frx", IsDefault = true },

                 new PrintingMap { Id = 5, SlNo = slNo++,ScreenCode=92, ScreenName="Labour GRN",TemplateName = "Standard", ReportName = "LabGRNPrintingStickerLabel.frx", IsDefault = true },





            };

        }
    }
}
