using V.SMART.Shared.Data.Master.Admin;

namespace V.SMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository
{
    public interface IUserRightsRepository : IRepository<UserRight>
    {
        Task<List<UserRight>> GetUserRightsWithScreensAsync(int userId);
    }
}
