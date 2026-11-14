using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.SalesAndLabour.LabourDC;
using V.SMART.Shared.Data.SalesAndLabour.Sales_Executor;
using V.SMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourDcOutgoing_Repository;
using V.SMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISales_ExecutorRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.SalesAndLabourRepository.HeatTreatmentSubProcess_Repository
{
	public class HeatTreatmentSubProcessRepository : Repository<HeatTreatmentSubProcess>, IHeatTreatmentSubProcessRepository
	{

		private readonly ApplicationDbContext _db;
		private readonly ILoggingService _loggingService;
		private readonly CurrentUserService _currentUserService;
		public HeatTreatmentSubProcessRepository(ApplicationDbContext db,ILoggingService loggingService,CurrentUserService currentUserService) : base(db, loggingService)
		{
			_db = db;
			_loggingService = loggingService;
			_currentUserService = currentUserService;
		}


	}
}
