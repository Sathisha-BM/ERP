using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProductionSCNAssyViewModel
{
    public class ProductionSCNAssySubVM
    {
        public int SCNSubId { get; set; }

        public int SCNId { get; set; }

        public int? RefReturnId { get; set; }
        public string? RefReturnNo { get; set; }
        public DateTime? RefReturnDate { get; set; }
        public int SlNo { get; set; }
        public int? ItemId { get; set; }

        public ItemVM? SelectedItem { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? MeasureUnit { get; set; }


        public decimal? QtyRec { get; set; }
        public decimal? AccQty { get; set; }
        public decimal? RejQty { get; set; }
        public string? RejReason { get; set; }

        public decimal? StockQty { get; set; }

        public decimal RewQty { get; set; }
        public string? RewReason { get; set; }
        public decimal? BalQty { get; set; }


        public string? InsNo { get; set; }
        public string? NCRNo { get; set; }

        public int? CostId { get; set; }
        public string? ProjectNo { get; set; }

        public string? Remark { get; set; }


        // UI-only fields
        public bool IsEditable { get; set; } = false;


    }
}
