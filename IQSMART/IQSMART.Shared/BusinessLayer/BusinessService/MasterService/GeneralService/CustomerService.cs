using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MudBlazor.Icons;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.GeneralService
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteCustomerAsync(int custId)
        {
            try
            {
                // Enquiry
                bool hasEnquiry = await _unitOfWork.EnquirySaless
                    .AnyAsync(e => e.CustId == custId);
                if (hasEnquiry)
                    return (false, "Cannot delete. Customer is referenced in Enquiry.");

                // Quotation
                bool hasQuote = await _unitOfWork.MfgQuotes
                    .AnyAsync(q => q.CustId == custId);
                if (hasQuote)
                    return (false, "Cannot delete. Customer is referenced in Quotation.");

                // Sales Order
                bool hasSalesOrder = await _unitOfWork.MfgPos
                    .AnyAsync(so => so.CustId == custId);
                if (hasSalesOrder)
                    return (false, "Cannot delete. Customer is referenced in Sales Order.");

                //Performa Invoice
                bool hasPerformaInvoice = await _unitOfWork.PerformaInvs
                    .AnyAsync(pi => pi.CustId == custId);
                if (hasPerformaInvoice)
                    return (false, "Cannot delete. Customer is referenced in Performa Invoice.");

                //Sales DC
                bool hasSalesDC = await _unitOfWork.MfgDcs
                    .AnyAsync(dc => dc.CustId == custId);
                if (hasSalesDC)
                    return (false, "Cannot delete. Customer is referenced in Sales DC.");


                return (true, "Customer can be safely deleted.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking customer delete eligibility", ex);
            }
        }

        public async Task<(List<Customer> customers, int TotalCount)> GetPagedCustomersAsync(
                    int pageNumber, int pageSize, string searchTerm)
        {
            var query = _unitOfWork.Customers.GetQueryable()
                        .AsNoTracking()
                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = $"%{searchTerm}%";
                query = query.Where(i =>
                    EF.Functions.Like(i.CustName, term) ||
                    EF.Functions.Like(i.CustAddr, term));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(i => i.CustId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Customer>> InstantSearchCustomersAsync(CustomerVM search)
        {
            return await _unitOfWork.Customers.InstantSearchCustomersAsync(search);
        }
    }
}
