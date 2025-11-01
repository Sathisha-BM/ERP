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

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.GeneralService
{
    public class VendorService : IVendorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VendorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(List<Vendor> vendors, int TotalCount)> GetPagedVendorsAsync(
            int pageNumber, int pageSize, string searchTerm)
        {
            var query = _unitOfWork.Vendors.GetQueryable()
                        .AsNoTracking()
                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = $"%{searchTerm}%";
                query = query.Where(i =>
                    EF.Functions.Like(i.VendorName, term) ||
                    EF.Functions.Like(i.VendorAddress, term));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(i => i.VendorCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Vendor>> InstantSearchVendorAsync(VendorVM search)
        {
            return await _unitOfWork.Vendors.InstantSearchVendorsAsync(search);
        }
    }
}

