using IQSMART.Shared.Data.Master.General;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry
{
    public class EnquiryPurchase
    {
        [Key]
        public int EnquiryId { get; set; }

        [Required]
        public bool PurchORSubCon { get; set; } = true;

        // 🔹 Vendor Information
        public int? VendorCode { get; set; }

        [ForeignKey(nameof(VendorCode))]
        public Vendor? Vendor { get; set; }

        [StringLength(10)]
        public string? Prefix { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression(@"^(?![\/-]+$)[0-9\/-]+$")]
        public string EnquiryNo { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Suffix { get; set; } = string.Empty;

        [Required]
        public DateTime EnquiryDate { get; set; } = DateTime.Now;


        public DateTime EnquiryDateNow { get; set; } = DateTime.Now;

        public bool EnquiryTally { get; set; } = false;

        [Required]
        public int? NoOfItems { get; set; }

        [StringLength(250)]
        public string? MainRemarks { get; set; }

        [StringLength(80)]
        public string? KindOfAttention { get; set; }

        public bool EnquiryShortClose { get; set; } = false;
        
        public bool Cancel { get; set; } = false;

        public DateTime? CancelDate { get; set; }

        [StringLength(500)]
        public string? CancellationRemarks { get; set; }
        
        public bool IsVendorAssign { get; set; } = false;

        [StringLength(100)]
        public string? POCName { get; set; }

        [Phone]
        [StringLength(15)]
        public string? POCContactNo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpactedReplayDate { get; set; }

        // 🔹 Audit Fields
        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // 🔹 Navigation Property for Sub Items
        //public ICollection<EnquiryPurchaseSub> EnquiryPurchaseSub { get; set; } = new List<EnquiryPurchaseSub>();
        //public virtual ICollection<EnquiryPurchaseVendor> EnquiryVendor { get; set; } = new List<EnquiryPurchaseVendor>();
        public virtual ICollection<EnquiryPurchaseVendorSub> EnquiryPurchaseVendorSubs { get; set; } = new List<EnquiryPurchaseVendorSub>();

        public virtual ICollection<EnquiryPurchaseSub> EnquiryPurchaseSub { get; set; } = new List<EnquiryPurchaseSub>();
        public virtual ICollection<EnquiryPurchaseVendor> EnquiryPurchaseVendor { get; set; } = new List<EnquiryPurchaseVendor>();

    }
}
