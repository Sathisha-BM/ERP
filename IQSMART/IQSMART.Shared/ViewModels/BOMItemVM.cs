using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class BOMItem
    {
        public int Id { get; set; }
        public int AssmblyID { get; set; }
        public int ItemID { get; set; }
        public decimal UtilQty { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public int? categoryCode { get; set; }
    }
}
