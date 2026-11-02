using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.Repository.IRepository.IFishRepository.IRawFishInspectionRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.FishRepository.RawFishInspectionRepository
{
    public class RawFishInspectionSubRepository : Repository<RawFishInspectionSub>, IRawFishInspectionSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public RawFishInspectionSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}
