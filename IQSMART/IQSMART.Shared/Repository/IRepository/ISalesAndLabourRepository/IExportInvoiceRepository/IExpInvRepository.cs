using IQSMART.Shared.Data.SalesAndLabour.Export;
using IQSMART.Shared.Data.SalesAndLabour.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IExportInvoiceRepository
{
    public interface IExpInvRepository : IRepository<ExpInv>
    {
        Task<string> GetLastExpInvNoAsync(string suffix);
    }
}
