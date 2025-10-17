using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Pages.Master_Module_pages.Store_Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing
{
    public class MaterialReq
    {
        [Key]
        public int MreqId { get; set; }

        public bool IsPurchOrSubCon { get; set; } = true; // True for Purchase, False for Subcontracting

        public bool IsManual { get; set; } = true;

        [Required]
        [StringLength(10)]
        public string MReqNo { get; set; }

        [Required]
        [StringLength(10)]
        public string Suffix { get; set; }

        [Required]
        public DateTime MreqDate { get; set; } = DateTime.Now;
        [Required]
        public DateTime MreqDateNow { get; set; } = DateTime.Now;

        //Customer
        public int? CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        public virtual Customer? Customer { get; set; }

        [Required]
        public int NoOfItems { get; set; }

        public string? Department { get; set; }

        public int? StoreId { get; set; }
        [ForeignKey(nameof(StoreId))]
        public virtual Store? Store { get; set; }


        [ForeignKey(nameof(AssyId))]
        public int? AssyId { get; set; }
        public virtual Item? Assembly { get; set; }

        [ForeignKey(nameof(SubAssyId))]
        public int? SubAssyId { get; set; }
        public virtual Item? SubAssembly { get; set; }
        
        public bool MreqCancel { get; set; } = false;


        public bool IsLevel1 { get; set; } = false;
        public bool IsLevel2 { get; set; } = false;
        public bool IsLevel3 { get; set; } = false;
        public bool IsLevel4 { get; set; } = false;

        public string? Level1Sign { get; set; }
        public string? Level2Sign { get; set; }
        public string? Level3Sign { get; set; }
        public string? Level4Sign { get; set; }

        public string? KindAttn { get; set; }

        public string? LastApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }


        [StringLength(500)]
        public string? MainRemark { get; set; }

        public bool PRTally { get; set; } = false;


        //Audit Fields
        [StringLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }= DateTime.Now;

        [StringLength(100)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


        // 🔗 Navigation Property (One-to-Many)
        public ICollection<MaterialReqSub>? MaterialReqSubs { get; set; }
    }

}
