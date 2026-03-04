using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Items
{
    public class ItemCustomerAssignRepository : Repository<ItemCustomerAssign>, IItemCustomerAssignRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ItemCustomerAssignRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

    }
}
