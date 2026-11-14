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
        public decimal? UnitPrice { get; set; }
        public decimal? MaterialCost { get; set; }

        public decimal? LaborCost { get; set; }
        public bool IsLabourMaterial { get; set; } = false;

        public decimal? TotalCost { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // GST Labour Cost
        public decimal? GSTLabourCost { get; set; }
        public string? GSTLabourCostType { get; set; }
        public decimal? Total_GSTLabourCost { get; set; }

        // Handling Charges
        public decimal? HandlingCharges { get; set; }
        public string? HandlingchargeType { get; set; }
        public decimal? Total_HandlingCost { get; set; }

        // GST Material Cost
        public decimal? GSTMaterialCost { get; set; }
        public string? GSTMaterialCostType { get; set; }
        public decimal? Total_GSTMaterialCost { get; set; }

        // Grand Total
        public decimal? GrandTotal { get; set; }
    }
}
