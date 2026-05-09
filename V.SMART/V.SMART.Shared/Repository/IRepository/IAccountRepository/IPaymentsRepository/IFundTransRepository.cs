using IQSMART.Shared.Data.AccountsModule;
using IQSMART.Shared.ViewModels.AccountsViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Repository.IRepository;

namespace IQSMART.Shared.Repository.IRepository.IAccountRepository.IPaymentsRepository
{
    public interface IFundTransRepository : IRepository<FundTrans>
    {
        Task<FundTransResult> GetWithFiltersAsync(FundTransFilter filter);
        Task<int> GetTotalCountAsync(FundTransFilter filter);
        Task<List<string>> LoadDistinctTransactionTypes();
    }
}
