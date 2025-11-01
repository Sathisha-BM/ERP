using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService
{
    public interface IVendorService
    {
        Task<(List<Vendor> vendors, int TotalCount)> GetPagedVendorsAsync(
            int pageNumber, int pageSize, string searchTerm);

        Task<List<Vendor>> InstantSearchVendorAsync(VendorVM search);
    }
}
