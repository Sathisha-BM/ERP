using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class CompMasterVM
    {
        public int CompId { get; set; }
        public int? ItemId { get; set; }
        public string Itemcode { get; set; }

        public int? RMId { get; set; } 
        public string RMCode { get; set; }
        public decimal Weight { get; set; }
        public bool IsDefaultRM { get; set; }


    }
}
