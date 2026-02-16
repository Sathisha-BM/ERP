using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.AdminViewmodel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.AdminRepository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly CurrentUserService _currentUserService;

        public UserRepository(
            ApplicationDbContext db,
            IPasswordHasher<User> passwordHasher,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        // ===================== LOGIN =====================
        public async Task<User?> LoginAsync(string username, string password)
        {
            try
            {
                var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == username && u.IsActive);
                if (user == null) return null;

                var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
                return result == PasswordVerificationResult.Success ? user : null;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in LoginAsync for username: {username}");
                return null;
            }
        }
    }
}
