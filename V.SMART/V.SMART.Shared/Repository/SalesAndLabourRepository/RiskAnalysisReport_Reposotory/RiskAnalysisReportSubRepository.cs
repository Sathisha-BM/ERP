using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport;
using V.SMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IRiskAnalysisReportRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.SalesAndLabourRepository.RiskAnalysisReport_Reposotory
{
    public class RiskAnalysisReportSubRepository : Repository<RiskAnalysisReportSub>, IRiskAnalysisReportSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public RiskAnalysisReportSubRepository(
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
