using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel
{
    public class RawFishGRNAllocationSubVM
    {
        public int RawFishGRNSubCode { get; set; }

        public int RawFishGRNCode { get; set; }

        public int SlNo { get; set; }

        public int? ItemId { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public ItemVM? SelectedItem { get; set; }

        public decimal Qty { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal? BalQty { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal? InvBalQty { get; set; }

        public string? Remark { get; set; }

        public bool IsEditable { get; set; } = false;

        public bool CanEditItem => (BalQty ?? 0) == (Qty);

        public bool ItemCancel { get; set; }


    }
}
