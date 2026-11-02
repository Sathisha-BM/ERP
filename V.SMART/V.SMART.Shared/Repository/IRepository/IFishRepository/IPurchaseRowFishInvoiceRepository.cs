using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;

namespace V.SMART.Shared.Repository.IRepository.IFishRepository
{
    public interface IPurchaseRowFishInvoiceRepository : IRepository<PurchaseRowFishInvoice>
    {

       Task<IEnumerable<PurchaseRowFishInvoice>> GetAllWithItemsAsync();

        //Task<List<PurchaseInvoiceVM>> SearchPurchaseInvAsync(PurchaseInvoiceVM search);
    }
}
