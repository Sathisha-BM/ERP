using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProuctionCompViewModel
{
    public class ProductionIssueCompSubVM
    {

        public int IssueSubId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int SlNo { get; set; }

        [Required]
        public int IssueId { get; set; }


        // Grouping / UI
        public int? GroupId { get; set; }
        public int BaseSlNo { get; set; }
        public bool IsFirstInGroup { get; set; }
        public bool IsEditable { get; set; }
        public int? TempId { get; set; }



        // IN Item
        public ItemVM? SelectedItemIn { get; set; }

        [Required]
        public int? ItemIdIn { get; set; }
        public string? ItemCodeIn { get; set; }
        public string? ItemNameIn { get; set; }

        [Required, Precision(18, 3)]
        public decimal? QtyIn { get; set; }

        [Precision(18, 3)]
        public decimal? BalQtyIn { get; set; }

        // OUT Item
        public ItemVM? SelectedItemOut { get; set; }

        [Required]
        public int? ItemIdOut { get; set; }
        public string? ItemCodeOut { get; set; }
        public string? ItemNameOut { get; set; }

        [Required, Precision(18, 3)]
        public decimal? QtyOut { get; set; }

        [Precision(18, 3)]
        public decimal? BalQtyOut { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        [Precision(18, 3)]
        public decimal? StockQty { get; set; }

        // References
        public int? RcSubId { get; set; }
        public string? RcNo { get; set; }
        public string? ProcessName { get; set; }

        public int? RefPoSubId { get; set; }
        public string? RefPoNo { get; set; }
        public DateTime? RefPoDate { get; set; }

        public int? CostId { get; set; }
        public string? ProjectNo { get; set; }

        [MaxLength(300)]
        public string? Remark { get; set; }

        [MaxLength(100)]
        public string? BatchNo { get; set; }

        public string? HeatNo { get; set; }

        public string TranType { get; set; } = string.Empty;


        // UI Flags
        public bool ShowInField { get; set; }
        public bool ShowOutField { get; set; }


        public bool HasOUTData => ItemIdOut.HasValue && QtyOut > 0;
        public bool HasInData => ItemIdIn.HasValue && QtyIn > 0;
        public bool HasValidData => HasOUTData && HasInData;
        public bool HasPartialData => HasOUTData ^ HasInData;
        public bool IsEmptyRow => !HasOUTData && !HasInData;
    }


}
