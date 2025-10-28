using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel
{
    public class MaterialReqVM
    {
        public int MreqId { get; set; }

        [Display(Name = "Request Type")]
        public bool IsPurchOrSubCon { get; set; } = true; // True = Purchase, False = Subcontract

        [Display(Name = "General Request")]
        public bool IsManual { get; set; } = true;

        [Required(ErrorMessage = "Material Request Number is required.")]
        [StringLength(10, ErrorMessage = "Material Request Number cannot exceed 10 characters.")]
        [Display(Name = "Material Request No.")]
        public string MReqNo { get; set; }

        [Required(ErrorMessage = "Suffix is required.")]
        [StringLength(10, ErrorMessage = "Suffix cannot exceed 10 characters.")]
        [Display(Name = "Suffix")]
        public string Suffix { get; set; }

        [Required(ErrorMessage = "Request Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Request Date")]
        public DateTime MreqDate { get; set; } = DateTime.Now;

        [Display(Name = "System Date")]
        public DateTime MreqDateNow { get; set; } = DateTime.Now;

        // Customer
        [Required(ErrorMessage = "Please select a customer.")]
        [Display(Name = "Customer")]
        public int? CustId { get; set; }
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Please specify the number of items.")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of items must be at least 1.")]
        [Display(Name = "No. of Items")]
        public int NoOfItems => MaterialReqSubVMs?.Count ?? 0;

        [Display(Name = "Department")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters.")]
        public string? Department { get; set; }

        [Display(Name = "Store")]
        public int? StoreId { get; set; }

        public string? StoreName { get; set; }

        [Display(Name = "Cancelled")]
        public bool MreqCancel { get; set; } = false;
        public string? CancelReason { get; set; }

        // Authorization Levels
        [Display(Name = "Level 1 Approved")]
        public bool IsLevel1 { get; set; } = false;

        [Display(Name = "Level 2 Approved")]
        public bool IsLevel2 { get; set; } = false;

        [Display(Name = "Level 3 Approved")]
        public bool IsLevel3 { get; set; } = false;

        [Display(Name = "Level 4 Approved")]
        public bool IsLevel4 { get; set; } = false;

        public bool IsAuthorized { get; set; } = false;

        [Display(Name = "Level 1 Signature")]
        public string? Level1Sign { get; set; }

        [Display(Name = "Level 2 Signature")]
        public string? Level2Sign { get; set; }

        [Display(Name = "Level 3 Signature")]
        public string? Level3Sign { get; set; }

        [Display(Name = "Level 4 Signature")]
        public string? Level4Sign { get; set; }

        [StringLength(150, ErrorMessage = "Attention text cannot exceed 150 characters.")]
        [Display(Name = "Kind Attention")]
        public string? KindAttn { get; set; }

        [Display(Name = "Last Approved By")]
        public string? LastApproved { get; set; }

        [Display(Name = "Approved Date")]
        public DateTime? ApprovedDate { get; set; }

        [StringLength(500, ErrorMessage = "Main Remark cannot exceed 500 characters.")]
        [Display(Name = "Main Remark")]
        public string? MainRemark { get; set; }

        [Display(Name = "Purchase Tally")]
        public bool PRTally { get; set; } = false;


        // Audit Fields
        [StringLength(100, ErrorMessage = "Created By name cannot exceed 100 characters.")]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100, ErrorMessage = "Modified By name cannot exceed 100 characters.")]
        [Display(Name = "Modified By")]
        public string? ModifiedBy { get; set; }

        [Display(Name = "Modified Date")]
        public DateTime? ModifiedDate { get; set; }


        [MinLength(1, ErrorMessage = "At least one Material Requisition item is required.")]
        [ValidateComplexType]
        public List<MaterialReqSubVM> MaterialReqSubVMs { get; set; } = new();
    }

}
