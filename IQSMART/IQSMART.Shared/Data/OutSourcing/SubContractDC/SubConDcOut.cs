using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing.SubContractDC
{
    public class SubConDcOut
    {
        [Key]
        public int DcId { get; set; }


        [StringLength(20)]
        public string? Prefix { get; set; }

        [Required, MaxLength(50)]
        public string DcNo { get; set; } = string.Empty;

        [StringLength(25)]
        public string Suffix { get; set; }

        [Required]
        public DateTime DcDate { get; set; } = DateTime.Now;

        [Required]
        public DateTime DcDateNow { get; set; } = DateTime.Now;

        [Required]
        public int StoreIssId { get; set; }
        [ForeignKey(nameof(StoreIssId))]
        public virtual Store StoreIssue { get; set; } = null!;

        [Required]
        public int NoOfItems { get; set; }

        [Precision(18, 3)]
        public decimal Qty { get; set; }

        [MaxLength(300)]
        public string? MainRemark { get; set; }

        public bool DcTally { get; set; }

        [Required]
        public int? VendorCode { get; set; }

        [ForeignKey(nameof(VendorCode))]
        public virtual Vendor? vendor { get; set; }

        public bool IsSameAsShipping { get; set; } = true;
        public int? ShipAddrsId { get; set; }

        [ForeignKey(nameof(ShipAddrsId))]
        public virtual VendorInDirect? Consinee { get; set; }


        [StringLength(13, ErrorMessage = "Invalid vehicle number length")]
        [RegularExpression(@"^$|^[A-Z]{2}[ -]?\d{1,2}[ -]?[A-Z]{1,2}[ -]?\d{4}$",ErrorMessage = "Invalid vehicle number format (e.g., KA01AB1234)")]
        public string? VehicleNo { get; set; }

        public int? ModeOfTransportId { get; set; }

        [StringLength(25, ErrorMessage = "From location cannot exceed 25 characters.")]
        public string? TransFrom { get; set; }

        [StringLength(25, ErrorMessage = "To location cannot exceed 25 characters.")]
        public string? TransTo { get; set; }


        public int? SubSupplyType { get; set; }

        [StringLength(200, ErrorMessage = "SubSupplyDesc cannot exceed 200 characters.")]
        public string? SubSupplyDesc { get; set; }

        [StringLength(20)]
        public string? EwayTransId { get; set; }
        [StringLength(100)]
        public string? EwayTransName { get; set; }
        [StringLength(15)]
        public string? EwayTransDocNo { get; set; }
        public DateTime? EwayBillDate { get; set; }

        [StringLength(150)]
        public string? EwayBillNumber { get; set; }


        public double? DcVal { get; set; }

        [StringLength(250, ErrorMessage = "SubSupplyType cannot exceed 250 characters.")]
        public string? MainRemarks { get; set; }
        public bool DcSign { get; set; }
        public bool Cancel { get; set; }

        public string? CancelReason { get; set; }


        /* FLAGS */
        public bool IsVendor { get; set; } = false;
        public bool DiffItemsOutIn { get; set; } = false;

        [StringLength(50)]
        public string? ContactPerson { get; set; }

        [StringLength(13)]
        public string? ContactNumber { get; set; }        // Navigation

        public bool IsWithoutPoDc { get; set; } = false;

        // Audit

        [Required, MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
        public virtual ICollection<SubConDcOutSub> SubConDcOutSubs { get; set; } = new List<SubConDcOutSub>();
    }
}
