using IQSMART.Shared.Data.OutSourcing.Purchase_Invoice;
using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseGRNVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseInvoiceVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseInvoice_Repository
{
    public interface IPurchaseInvoiceRepository: IRepository<PurchaseInvoice>
    {
       
        Task<IEnumerable<PurchaseInvoice>> GetAllWithItemsAsync();

        //Task<List<PurchaseInvoiceVM>> SearchPurchaseInvAsync(PurchaseInvoiceVM search);
    }
}
