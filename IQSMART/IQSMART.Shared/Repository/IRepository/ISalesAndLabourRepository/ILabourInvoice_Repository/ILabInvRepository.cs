using IQSMART.Shared.Data.SalesAndLabour_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgQuotation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository
{
    public interface ILabInvRepository: IRepository<LabInv>
    {
        Task<IEnumerable<LabInv>> GetAllWithItemsAsync();
        Task<string> GetLastLabInvoiceNoAsync(string suffix);
    }
}
