using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MfgAndlabourViewModel.RiskAnalysisReportViewModel
{
    public class RiskAnalysisReporSubVM
    {
        public int RiskSubId { get; set; }
        public int RiskId { get; set; }
        public int? RefPoSubId { get; set; }

        

        public int ItemId { get; set; }
        public ItemVM? SelectedItem { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        

        
        public decimal Qty { get; set; }
        public int SlNo { get; set; }

        public int EnquiryId { get; set; }
        public string? EnquiryNo { get; set; }
        //public string? Suffix { get; set; }
        public DateTime? EnquiryDate { get; set; }

        public int PoId { get; set; }
        public string? PoNo { get; set; }
        public string? Suffix { get; set; }
        public DateTime? PoDate { get; set; }

       
    }
}
