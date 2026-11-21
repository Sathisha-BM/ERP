using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MasterViewModel.InventoryViewModel
{
    public class AssemblyCostingTrackVM
    {
        public int TrackNo { get; set; }

        public string? Assembly { get; set; }
        public string? AssemblyName { get; set; }

        public int SlNo { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }

        public decimal UtilQty { get; set; }
        public decimal? UnitPrice { get; set; } = 0;
        public decimal? MaterialCost { get; set; }=0;

        public decimal? LaborCost { get; set; } = 0;
        public bool IsLabourMaterial { get; set; } = false;

        public decimal? TotalCost { get; set; } = 0;

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // GST Labour Cost
        public decimal? GSTLabourCost { get; set; } = 0;
        public string? GSTLabourCostType { get; set; }
        public decimal? Total_GSTLabourCost { get; set; } = 0;

        // Handling Charges
        public decimal? HandlingCharges { get; set; }= 0;
        public string? HandlingchargeType { get; set; }
        public decimal? Total_HandlingCost { get; set; } = 0;

        // GST Material Cost
        public decimal? GSTMaterialCost { get; set; } = 0;
        public string? GSTMaterialCostType { get; set; }
        public decimal? Total_GSTMaterialCost { get; set; } = 0;

        // Grand Total
        public decimal? GrandTotal { get; set; }
    }
}
