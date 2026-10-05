using AutoMapper;
using FastReport;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionReportService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.ProductionReportService
{
 
    public class ProductionSummaryService : IProductionSummaryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IReportExecutor _report;

        public ProductionSummaryService(IUnitOfWork unitOfWork, ICommonService commonService, IReportExecutor report, CurrentUserService userService, ILoggingService logs, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _report = report;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
        }

        public async Task<DataTable> Getproduction(string Doctype, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@fromdate", fromDate ?? (object)DBNull.Value),
                    new SqlParameter("@todate", toDate ?? (object)DBNull.Value)
                };
                var result = await _report.ExecuteDataTableAsync("Sp_ProductionSummary", parameters);

                return result ?? new DataTable();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error executing stored procedure Sp_ProductionSummary");
                return new DataTable();
            }
        }
    }
}
