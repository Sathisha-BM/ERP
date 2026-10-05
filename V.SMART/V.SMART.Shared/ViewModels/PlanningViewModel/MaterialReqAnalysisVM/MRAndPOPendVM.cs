using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.PlanningViewModel.MaterialReqAnalysisVM
{
    public class MRAndPOPendVM
    {
        public int ItemId { get; set; }

        public string? CustName { get; set; }
        public string? RefPoNo { get; set; }

        public string? ItemCode { get; set; }
        public string? Desc { get; set; }

        public decimal? UtilityQty { get; set; }
        public decimal? ReqQty { get; set; }

        
        public decimal? AssyCompStokQty { get; set; }
        public decimal? RMStockQty { get; set; }
        public decimal? AssyCompDiffQty { get; set; }
        public decimal? RMDiffQty { get; set; }
        public string? MReqNo { get; set; }
        public decimal MReqQty { get; set; }
        public decimal MReqBalQty { get; set; }
        public string? PONo { get; set; }
        public decimal POQty { get; set; }
        public decimal POBalQty { get; set; }

        public string MaterialType { get; set; }








    }
}
