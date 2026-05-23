using IQSMART.Shared.Data;
using IQSMART.Shared.Data.CashFlow.ServiceBills;
using IQSMART.Shared.Repository.IRepository.ICashFlowRepository.IServiceBillsRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Repository;
using V.SMART.Shared.Services;

namespace IQSMART.Shared.Repository.CashFlowRepository.ServiceBillsRepository
{
    public class ServiceBillsRepository:Repository<ServiceBills>, IServiceBillsRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ServiceBillsRepository(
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
