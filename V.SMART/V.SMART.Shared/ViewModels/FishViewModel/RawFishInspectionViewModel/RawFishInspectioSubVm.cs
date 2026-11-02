using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel
{
    public class RawFishInspectioSubVm 
    {
            public int InspectionSubId { get; set; }

            [Required]
            public int InspectionId { get; set; }

            [Required]
            public int SlNo { get; set; }

            public ItemVM? SelectedItem { get; set; }

            [Required(ErrorMessage = "Please select ItemCode.")]
            public int ItemId { get; set; }
         
            public string Itemcode{get; set;}

            public string ItemName { get; set; }

            public decimal Qty {  get; set; }

            [Required(ErrorMessage = "Accept Qty is Required")]
            [Range(0.001, double.MaxValue, ErrorMessage = "Accept Qty must be greater than 0.")]
            [Precision(18, 3)]
            public decimal AcceptQty { get; set; }

            public decimal BalQty { get; set; }

            [Precision(18, 3)]
            public decimal RejectQty { get; set; }

            [Precision(18, 3)]
            public decimal ReworkQty { get; set; }

            public decimal Count { get; set; } = 0;

            public decimal Decomposition { get; set; } = 0;

            public string? Blood { get; set; } = string.Empty;

            public decimal Temperature { get; set; } = 0;

            public string? Smell { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? Remark { get; set; }

             public bool IsEditable { get; set; } = false;
    }
}
