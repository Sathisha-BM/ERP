using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Data;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService
{
    public class ReportExecutor : IReportExecutor
    {
        private readonly ApplicationDbContext _context;

        public ReportExecutor(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<T>> ExecuteAsync<T>(
            string procedureName,
            params SqlParameter[] parameters) where T : class
        {
            try
            {
                // Build SQL
                string sql = $"EXEC {procedureName}";

                if (parameters != null && parameters.Length > 0)
                {
                    sql += " " + string.Join(", ",
                        parameters.Select(x => x.ParameterName));
                }

                return await _context
                    .Set<T>()
                    .FromSqlRaw(sql, parameters)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Error while executing procedure: {procedureName}",
                    ex);
            }
        }
    }
}
