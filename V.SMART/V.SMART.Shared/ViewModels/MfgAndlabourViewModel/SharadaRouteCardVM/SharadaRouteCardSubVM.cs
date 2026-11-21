using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MfgAndlabourViewModel.SharadaRouteCardVM
{
    public class SharadaRouteCardSubVM
    {
        public int RcSubId { get; set; }

        [Required]
        public int RCId { get; set; }
     

        [Required]
        public int SlNo { get; set; }

        [Required(ErrorMessage = "Please select ItemCode.")]
        public int? ItemId { get; set; }
        public ItemVM? SelectedItem { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Specification { get; set; }
        public string? MeasureUnit { get; set; }
        public string? HSNCode { get; set; }


        [Precision(18, 3)]
        public decimal UnitConvert { get; set; }

        [Required(ErrorMessage = "Accept Qty is Required")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Accept Qty must be greater than 0.")]
        [Precision(18, 3)]
        public decimal AcceptQty { get; set; }
        public decimal BalQty { get; set; }


        public int? RefLabScnSubid { get; set; } = null;

        public string ? RefLabScnNo { get; set; }

        public DateTime? RefLabScnDate { get; set; }

        public string? RefGRNo { get; set; }

        public string? RefDcNo { get; set; }


        public bool ItemCancel { get; set; } = false;

        [MaxLength(500)]
        public string? Remark { get; set; }

        public bool IsEditable { get; set; } = false;

        [MaxLength(30)]
        public string? BatchNo { get; set; }

    }
}
