using IQSMART.Shared.Data.Master.Inventory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.ViewModels
{
    public class ItemVM
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Rate { get; set; }
        public string measureUnit { get; set; }
        public string HsnCode { get; set; }
        public string SACCode { get; set; }

        public decimal CGSTRate { get; set; }
        public decimal SGSTRate { get; set; }
        public decimal IGSTRate { get; set; }


        public string Hide { get; set; }
        public string Specification { get; set; }
        public string Category { get; set; }
        public string TypeOfItem { get; set; }
        public string? DrawingNo { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public bool IsActive { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

    }
}
