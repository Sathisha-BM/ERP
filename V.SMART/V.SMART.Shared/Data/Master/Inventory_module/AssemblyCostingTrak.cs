using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.Master.Inventory_module
{
    public class AssemblyCostingTrak
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public int? RecNo { get; set; }


        [Required]
        public int AssemblyID { get; set; }

        [Required]
        public int PartItemId { get; set; }

        [Precision(18, 3)]
        public decimal UtilQty { get; set; }

        [Required]
        public int SlNo { get; set; }

        [Precision(18, 3)]
        public decimal? UnitPrice { get; set; }

        [Precision(18, 3)]
        public decimal? MaterialCost { get; set; }

        [Precision(18, 3)]
        public decimal? LaborCost { get; set; }

        [Precision(18, 3)]
        public decimal? TotalCost { get; set; }

        [Precision(18, 3)]
        public decimal? AssemblyCost { get; set; }


        public bool IsLabourMaterial { get; set; } = false;

        [Precision(18, 3)]
        public decimal? GSTLabourCost { get; set; }

        public bool isGSTLabourCostRuporper { get; set; } = false;

        [Precision(18, 3)]
        public decimal? TotGSTLabourCost { get; set; }

        [Precision(18, 3)]
        public decimal? HandlingCharges { get; set; }

        public bool isHandlingChargesRuporper { get; set; } = false;

        [Precision(18, 3)]
        public decimal? TotHandlingCharges { get; set; }

        [Precision(18, 3)]
        public decimal? GSTMaterialCost { get; set; }

        public bool isGSTMaterialCostRuporper { get; set; } = false;

        [Precision(18, 3)]
        public decimal? TotGSTMaterialCost { get; set; }

        [Precision(18, 3)]
        public decimal? GrandTotal { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


    }
}
