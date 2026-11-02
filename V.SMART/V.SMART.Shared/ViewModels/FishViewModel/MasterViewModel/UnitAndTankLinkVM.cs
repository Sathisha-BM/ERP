using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel
{
    public class UnitAndTankLinkVM
    {
        public int UnitAndTankLinkCode { get; set; }

        [Required(ErrorMessage = "Please select Unit.")]
        public string UnitCode { get; set; }

        

        [Required(ErrorMessage = "Please select Tank.")]
        public string TankCode { get; set; }

        

        public bool IsSystemDefined { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
