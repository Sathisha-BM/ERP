using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel
{
    public class LabourTrackSummaryVM
    {
        //Customer
        public int CustId { get; set; }
        public string CustName { get; set; }

        //PO Details
        public int PoId { get; set; }
        public string PONo { get; set; }
        public DateTime PODate { get; set; }
        public string POStatus { get; set; }


        //Labour GRN
        public int GRNId { get; set; }
        public string GRNNo { get; set; }
        public DateTime? GRNDate { get; set; }
        public string GRNStatus { get; set; }


        //Labour SCN
        public int SCNId { get; set; }
        public string SCNNo { get; set; }
        public DateTime? SCNDate { get; set; }
        public string SCNStatus { get; set; }


        //Labour DC
        public int DCId {get; set; }
        public string DCNo { get; set; }
        public DateTime? DCDate { get; set; }
        public string DCStatus { get; set; }


        // Labour Invoice
        public int InvId { get; set; }
        public string InvNo { get; set; }
        public DateTime? InvDate { get; set; }
        public string InvStatus { get; set; }

    }
}
