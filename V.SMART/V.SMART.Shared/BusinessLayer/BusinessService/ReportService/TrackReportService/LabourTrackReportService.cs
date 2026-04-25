using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.ReportViewModel.PoPendingModel;
using System.Data.SqlClient;
using V.SMART.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SqlParameter = Microsoft.Data.SqlClient.SqlParameter;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService
{
    public class LabourTrackReportService : ILabourTrackReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;

        private readonly ApplicationDbContext _context;

        public LabourTrackReportService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _context = context; 
        }

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);


        public async Task<List<string>> GetDocumentNumbersAsync(int custId, string docType)
        {
            //return await _db.Documents
            //    .Where(x => x.CustId == custId && x.DocType == docType)
            //    .Select(x => x.DocNo)
            //    .Distinct()
            //    .ToListAsync();
            return null;
        }

        public async Task<List<LabourTrackDetailVM>> GetLabourTrackReportAsync(
            int? custId,
            string? docType,
            string? docNo,
            int? itemId)
        {
            //var query = _unitOfWork.LabourTracks.AsQueryable();

            //if (custId.HasValue)
            //    query = query.Where(x => x.CustId == custId);

            //if (!string.IsNullOrEmpty(docType))
            //    query = query.Where(x => x.DocType == docType);

            //if (!string.IsNullOrEmpty(docNo))
            //    query = query.Where(x => x.DocNo == docNo);

            //if (itemId.HasValue)
            //    query = query.Where(x => x.ItemId == itemId);

            //return await query.Select(x => new LabourTrackDetailVM
            //{
            //    DocNo = x.DocNo,
            //    ItemCode = x.Item.ItemCode,
            //    ItemName = x.Item.ItemName,
            //    SentQty = x.SentQty,
            //    ReceivedQty = x.ReceivedQty
            //}).ToListAsync();

            return new List<LabourTrackDetailVM>();
        }
        public async Task<List<PurchasePoPendingListVM>> GetPurchasePoListReport(string status)
        {
            try
            {
                var statusParam = new SqlParameter(
                    "@Status",
                    string.IsNullOrWhiteSpace(status)
                        ? DBNull.Value
                        : status
                );

                return await _context
                    .Set<PurchasePoPendingListVM>()
                    .FromSqlRaw(
                        "EXEC Sp_GetPurchasePosPendingList @Status",
                        statusParam)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Optional: log error here
                throw;
            }
        }
    }
}
