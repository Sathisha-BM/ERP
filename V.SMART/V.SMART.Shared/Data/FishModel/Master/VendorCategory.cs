using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class VendorCategory
    {

        [Key]
        public int VendorCategoryCode { get; set; }

        [Required(ErrorMessage = "Category Name is required.")]
        [MaxLength(100, ErrorMessage = "Category Name must be at most 100 characters.")]
        public string VendorCategoryName { get; set; }


        [MaxLength(250, ErrorMessage = "Category Name must be at most 250 characters.")]
        public string? CategoryDesc { get; set; }

        public bool IsSystemDefined { get; set; } = false;

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ICollection<Vendor> Vendors { get; set; }
    }
}
