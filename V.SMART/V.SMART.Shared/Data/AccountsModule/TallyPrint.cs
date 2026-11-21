using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.AccountsModule
{
    public class TallyPrint
    {
        public int id { get; set; }

        public string? ScrColName { get; set; }

        public string? PrintName { get; set; }

        public int type { get; set; } = 0;
    }
}
