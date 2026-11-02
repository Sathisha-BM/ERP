using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class UnitAndTankLink
    {
        [Key]
        public int UnitAndTankLinkCode { get; set; }

        public string UnitCode { get; set; }

        public string TankCode { get; set; }

        public bool IsSystemDefined { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
