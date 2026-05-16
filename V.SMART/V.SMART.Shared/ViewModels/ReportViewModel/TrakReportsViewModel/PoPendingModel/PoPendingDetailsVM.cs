using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel
{
    public class PoPendingDetailsVM
    {
      
        public string Name { get; set; }
        public string PoNo { get; set; }
        public DateTime PoDate { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal BalQty { get; set; }
        public decimal StockQty { get; set; }
        public DateTime DueDate { get; set; }
        public string HSNCode { get; set; }
    }
}
