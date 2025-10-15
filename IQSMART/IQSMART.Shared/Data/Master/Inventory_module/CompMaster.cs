using IQSMART.Shared.Data.Master.Inventory;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.Data.Master.Inventory_module
{
    public class CompMaster
    {
        [Key]
        public int CompId { get; set; }
        public int? ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public Item? ComponentItem { get; set; }

        [Required(ErrorMessage = "Please select Raw-Material")]
        public int? RMId { get; set; }

        [ForeignKey(nameof(RMId))]
        public Item? RawMaterial { get; set; }

        [Precision(18, 3)]
        [Required(ErrorMessage = "Please Enter Raw-Material Weight")]
        public decimal Weight { get; set; }
        public string? OtherDet { get; set; }
        public bool LabWORM { get; set; } = false;
        public bool IsDefaultRM { get; set; }

    }
}
