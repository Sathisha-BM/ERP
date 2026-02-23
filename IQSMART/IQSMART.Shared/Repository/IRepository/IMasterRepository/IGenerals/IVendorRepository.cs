using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface IVendorRepository : IRepository<Vendor>
    {
        Task<bool> ExistsByNameAsync(string VendorName, int? excludeId = null);
        Task<List<Vendor>> InstantSearchVendorsAsync(VendorVM search);
    }
}
