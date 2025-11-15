using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inventory_Stock_.ToolCrib;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IToolCribReturnRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InventoryStockRepository.ToolCribReturnRepo
{
    public class ToolCribReturnSubRepository : Repository<ToolCribReturnSub>, IToolCribReturnSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ToolCribReturnSubRepository(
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
