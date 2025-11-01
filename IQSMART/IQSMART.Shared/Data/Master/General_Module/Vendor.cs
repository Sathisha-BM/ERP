using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory_module;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.Data.Master.General
{
    public class Vendor
    {
        [Key]
        public int VendorCode { get; set; } // int

        [Required(ErrorMessage = "Please enter Supplier Name")]
        [StringLength(100, ErrorMessage = "Vendor/Supplier Name cannot exceed 100 characters.")]
        public string VendorName { get; set; }
        [Required(ErrorMessage = "Please enter Supplier Address")]
        [StringLength(250, ErrorMessage = "Vendor/Supplier Address cannot exceed 250 characters.")]
        public string VendorAddress { get; set; }

        [StringLength(10, ErrorMessage = "PAN No must be 10 characters")]
        public string? PANNo { get; set; }


        [StringLength(15, ErrorMessage = "Contact No should not be exceed 15 characters.")]
        public string? ContactNo { get; set; }

        [StringLength(250, ErrorMessage = "Scope of should not be exceed 250 characters.")]
        public string? Scope { get; set; }

        [Required(ErrorMessage = "Please enter GSTNo.")]
        [StringLength(15, ErrorMessage = "GST No. should not exceed 15 characters.")]
        public string GSTNo { get; set; }

        [StringLength(15, ErrorMessage = "Customer code should not be exceed 15 characters.")]
        public string? CustomerCode { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Open Balance must be non-negative")]
        [Precision(18, 2)]
        public decimal? OpenBal { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Pending Balance must be non-negative")]

        [Precision(18, 2)]
        public decimal? OpenBalPndg { get; set; }

        public DateTime? OpenBalDate { get; set; }


        [EmailAddress(ErrorMessage = "Enter valid Email Address")]
        [StringLength(100, ErrorMessage = "Email address should not be exceed 100 characters.")]
        public string? Email { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage = "Please select Business Type")]
        public string BusiType { get; set; }
        public bool Inactive { get; set; }
        public bool SSI { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100, ErrorMessage = "Bank Details should not be exceed 100 characters.")]
        public string? BankName { get; set; }

        [StringLength(20, MinimumLength = 5, ErrorMessage = "Account number must be between 5 and 20 characters.")]
        public string? BankAccountNo { get; set; }

        [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "IFSC code must be exactly 11 characters.")]
        public string? BankIFSCCode { get; set; }

        [StringLength(100, MinimumLength = 3, ErrorMessage = "Branch name must be between 3 and 100 characters.")]
        [RegularExpression(@"^[A-Za-z\s\-]+$", ErrorMessage = "Branch name can only contain letters, spaces, and hyphens.")]
        public string? BankBranchName { get; set; }

        [Required(ErrorMessage = "State name is required")]
        [StringLength(100)]
        public string StateName { get; set; }
        [ForeignKey("StateCode")]
        public State State { get; set; }

        [Required(ErrorMessage = "Please select State")]
        public int StateCode { get; set; }

        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        public string? Location { get; set; }

        [Required]
        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be exactly 6 digits and cannot start with 0")]
        [StringLength(6)]
        public string PinCode { get; set; }

        public float? TDS { get; set; }
        public float? TDSExmptdAmt { get; set; }
        public float? TDSBillval { get; set; }
        public float? TDSDeductper { get; set; }

        public bool TdsDeduct { get; set; }
        public bool IsitPurch { get; set; } = true;
        public bool IsitSubCon { get; set; } = true;

        [StringLength(500, ErrorMessage = "Remarks should not be exceed 500 characters.")]
        public string? Remarks { get; set; }

        [StringLength(50, ErrorMessage = "TAN No. should not be exceed 50 characters.")]
        public string? TANNo { get; set; }

        [StringLength(50, ErrorMessage = "CIN No. should not be exceed 50 characters.")]
        public string? CINNo { get; set; }

        [StringLength(100, ErrorMessage = "Country should not be exceed 100 characters.")]
        public string? Country { get; set; }

        public bool RejectionRetract { get; set; }

        public bool RejectRetrackSCN { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Distance must be non-negative")]
        public float Distance { get; set; }
        public bool TaxValidate { get; set; }

        [StringLength(500, ErrorMessage = "TermsAndCondition should not be exceed 500 characters.")]
        public string? TermsAndCondition { get; set; } // varchar(MAX)

        [StringLength(50, ErrorMessage = "Year Of Established  should not be exceed 50 characters.")]
        public string? YearOfEstd { get; set; }

        [StringLength(50, ErrorMessage = "Previous Year Turnover should not be exceed 50 characters.")]
        public string? PreviousYearTurnover { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "No of Employee must be non-negative")]

        public int NoofEmployee { get; set; }

        [StringLength(50)]
        public string? ProdMfg { get; set; }

        public string? MajorCust { get; set; }

        public string? MfgFacility { get; set; }

        public string? InspectionFacility { get; set; }

        public string? AnyQualSysFoll { get; set; }


        public string? AnyProdApprvl { get; set; }

        [StringLength(5)]
        public string? CouldMeetQuantityReq { get; set; }

        [StringLength(50, ErrorMessage = "Company Type should not be exceed 50 characters.")]
        public string? CompnyType { get; set; }

        [StringLength(5)]
        public string? ManintngDocs { get; set; }
        [StringLength(5)]
        public string? FAIMaintained { get; set; }

        [StringLength(5)]
        public string? FODMaintained { get; set; }

        [Required(ErrorMessage = "Please select Currency Type")]
        public int? CurrId { get; set; }

        [ForeignKey("CurrId")]
        public Currency Currency { get; set; }

        public ICollection<VendorContact> VendorContacts { get; set; } = new List<VendorContact>();
        public ICollection<VendorInDirect> VendorInDirects { get; set; } = new List<VendorInDirect>();

        // Relationships or Navigation Properties
        public ICollection<ItemSub> ItemSubs { get; set; } = new List<ItemSub>();
    }
}
