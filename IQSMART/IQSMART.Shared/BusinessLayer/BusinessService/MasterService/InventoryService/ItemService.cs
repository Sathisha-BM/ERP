using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteItemAsync(int itemId)
        {
            try
            {
                //Enquiry
                bool hasEnquirySub = await _unitOfWork.EnquirySalesSubs
                    .AnyAsync(es => es.ItemId == itemId);
                if (hasEnquirySub)
                    return (false, "Cannot delete. Item is referenced in Enquiry Sales.");

                //Quotation
                bool hasQuoteSub = await _unitOfWork.MfgQuoteSubs
                    .AnyAsync(os => os.ItemId == itemId);
                if (hasEnquirySub)
                    return (false, "Cannot delete. Item is referenced in Enquiry Sales.");

                //MfgPO
                bool hasMfgPoSub = await _unitOfWork.MfgPoSubs
                    .AnyAsync(ps => ps.ItemId == itemId);
                if (hasMfgPoSub)
                    return (false, "Cannot delete. Item is referenced in Mfg PO.");

                //SalesDC
                bool hasSalesDCSub = await _unitOfWork.MfgDcSubs
                    .AnyAsync(ds => ds.ItemId == itemId);
                if (hasSalesDCSub)
                    return (false, "Cannot delete. Item is referenced in Sales DC.");


                return (true, "Item can be safely deleted.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking item delete eligibility", ex);
            }
        }

        public async Task<List<Item>> InstantSearchItemsAsync(ItemVM search)
        {
            if (search.TypeOfItem != null)
            {
                if (search.TypeOfItem == "Brought-Out")
                {
                    search.TypeOfItem = "BtOt";
                }
                else
                {
                    search.TypeOfItem = "Mfg";
                }
            }
            return await _unitOfWork.ItemRepositories.InstantSearchItemsAsync(search);
        }

        public async Task DeleteItemAsync(int itemId)
        {
            var item = await _unitOfWork.ItemRepositories.GetAsync(itemId);

            if (item != null)
            {
                await _unitOfWork.ItemRepositories.DeleteAsync(item);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<(List<Item> Items, int TotalCount)> GetPagedItemsAsync(
                        int pageNumber, int pageSize, string searchTerm)
        {
            var query = _unitOfWork.ItemRepositories.GetQueryable()
                        .AsNoTracking()
                        .AsQueryable();


            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = $"%{searchTerm}%";
                query = query.Where(i =>
                    EF.Functions.Like(i.ItemCode, term) ||
                    EF.Functions.Like(i.ItemName, term));

            }

            int totalCount = await query.CountAsync();

            var items = await query
                    .OrderByDescending(i => i.ItemId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return (items, totalCount);
        }

    }
}
