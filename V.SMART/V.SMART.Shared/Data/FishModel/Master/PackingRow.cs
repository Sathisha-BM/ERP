using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class PackingRow
    {
            [Key]
            public int id { get; set; }

            public int SlNo { get; set; }

            public int RefRebaggingid {  get; set; }
            [ForeignKey(nameof(RefRebaggingid))]
            public virtual ReBaggingMixingFishMeal RefRebagging {  get; set; }

            public string MaterialName { get; set; } = "";
            public decimal Qty { get; set; }
        
    }
}
