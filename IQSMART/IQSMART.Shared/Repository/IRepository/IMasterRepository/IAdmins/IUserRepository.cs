using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.AdminViewmodel;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> LoginAsync(string username, string password);

    }

}
