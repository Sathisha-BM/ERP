using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseGRNVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseGRN_Repository
{
    public interface IPurchaseGRNRepository: IRepository<PurchaseGRN>
    {
        Task<string> GetLastGRNNoAsync(string suffix);
        Task<IEnumerable<PurchaseGRN>> GetAllWithItemsAsync();

        Task<List<PurchaseGRNVM>> SearchPurchaseGRNAsync(PurchaseGRNVM search);
    }
}
