using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inventory_Stock_.InterStoreTransfer;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IStoreInterTransferRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InventoryStockRepository.StoreInterTransferRepository
{
    public class StoreInterTransSubRepository : Repository<StoreInterTransSub>, IStoreInterTransSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;

        public StoreInterTransSubRepository(ApplicationDbContext db, ILoggingService loggingService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
        }

    }
}
