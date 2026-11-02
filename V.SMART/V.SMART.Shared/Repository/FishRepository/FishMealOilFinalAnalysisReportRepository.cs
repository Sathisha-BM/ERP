using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Repository.IRepository.IFishRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.FishRepository
{
    public class FishMealOilFinalAnalysisReportRepository : Repository<FishMealOilFinalAnalysisReport> , IFishMealOilFinalAnalysisReportRepository
    {

        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public FishMealOilFinalAnalysisReportRepository(ApplicationDbContext db, ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}
