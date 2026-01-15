using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.Data.OutSourcing.PurchaseSCN;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseSCNVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseSCN_Repository
{
    public interface IPurchaseSCNRepository: IRepository<PurchaseSCN>
    {

        Task<string> GetLastSCNNoAsync(string suffix);
        Task<List<PurchaseSCNVM>> SearchPurchaseSCNAsync(PurchaseSCNVM search);
    }
}
