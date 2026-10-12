using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Data.Master.General_Module;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.MasterService.GeneralService
{
    public class RiskAnalysisMasterService : IRiskAnalysisMasterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private object _context;
        private readonly ForeignKeyUsageChecker _fkChecker;
        private readonly IMapper _mapper;

        private readonly IReportExecutor _report;
        public RiskAnalysisMasterService(
           IUnitOfWork unitOfWork,
           CurrentUserService userService,
           ICommonService commonService, ForeignKeyUsageChecker foreignKeyUsageChecker,
           ILoggingService logs, IMapper mapper, IReportExecutor report)
        {

            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _unitOfWork = unitOfWork;
            _logs = logs;
            _report = report;
            _fkChecker = foreignKeyUsageChecker;
            _mapper = mapper;
        }
        public async Task<RiskAnalysisMaster?> GetLatestMasterAsync()
        {
            var masters = await _unitOfWork.RiskAnalysisMasters.GetAllAsync();

            return masters
                .OrderByDescending(x => x.RiskMasterId)
                .FirstOrDefault();
        }
        public async Task<bool> ExistsByDescriptionAsync(string description)
        {
            description = description?.Trim();

            return await _unitOfWork.RiskAnalysisMasters.AnyAsync(x =>
                x.Description != null &&
                x.Description.Trim().ToLower() == description.ToLower());
        }
        public async Task UpdateReviewHeadersForAllAsync(string? reviewHeaders)
        {
            // NEW: block edit/delete of headers that have data
            var locked = await GetLockedHeadersAsync();
            var newNames = string.IsNullOrWhiteSpace(reviewHeaders)
                ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                : JsonSerializer.Deserialize<Dictionary<string, bool>>(reviewHeaders)!
                      .Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var h in locked)
            {
                if (!newNames.Contains(h))
                    throw new InvalidOperationException(
                        $"Header '{h}' already has saved data. You cannot edit or delete it.");
            }
            // NEW END



            var masters =
                await _unitOfWork.RiskAnalysisMasters.GetAllAsync();

            foreach (var master in masters)
            {
                master.ReviewHeaders = reviewHeaders;
            }

            await _unitOfWork.SaveAsync();
        }
        public async Task<RiskAnalysisMaster> UpsertContractMasterAsync(RiskAnalysisMaster master)
        {
            var changes = new StringBuilder();
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (master == null)
                    throw new ArgumentNullException(nameof(master));

                master.Description = master.Description?.Trim();

                var isDuplicate = await _unitOfWork.RiskAnalysisMasters.AnyAsync(x => x.Description == master.Description && x.RiskMasterId != master.RiskMasterId);

                if (isDuplicate)
                    throw new InvalidOperationException("Description already exists.");

                if (master.RiskMasterId == 0)
                {
                    master.CreatedBy = await _currentUserService.GetUsernameAsync();
                    master.CreatedDate = DateTime.UtcNow;
                    await _unitOfWork.RiskAnalysisMasters.CreateAsync(master);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Description {master.Description}:  set to Slno '{master.RiskMasterId}'");
                }
                else
                {

                    var existing = await _unitOfWork.RiskAnalysisMasters.GetAsync(master.RiskMasterId);

                    if (existing == null)
                        throw new InvalidOperationException("Record not found.");

                    existing.Description = master.Description.ToString();
                    existing.ModifiedBy = await _currentUserService.GetUsernameAsync();
                    existing.ModifiedDate = DateTime.Now;

                    var parentChanges = GetPropertyChanges(existing, master);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, master.RiskMasterId == 0 ? "Master Description Created" : "Master Description Created");

                return master;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in UpsertContractMasterAsync()");
                throw;
            }
        }
        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
        {
            var sb = new StringBuilder();
            foreach (var prop in typeof(TSource).GetProperties())
            {
                var vmProp = typeof(TTarget).GetProperty(prop.Name);
                if (vmProp == null) continue;

                var oldVal = prop.GetValue(entity)?.ToString() ?? "null";
                var newVal = vmProp.GetValue(vm)?.ToString() ?? "null";

                if (oldVal != newVal)
                    sb.AppendLine($"{prop.Name}: '{oldVal}' → '{newVal}'");
            }
            return sb.ToString();
        }
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Enquiry Sales",
                action: action,
                additionalInfo: changes.ToString()
            );
        }
        public async Task<(List<RiskAnalysisMasterVM> RiskAnalysisMasterServiceVM, int TotalCount)>
                  SearchWithDynamicReviewMasterFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.RiskAnalysisMasters
                    .GetQueryable()
                    .AsNoTracking();

                // Apply Filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        query = RiskMasterstudyFilterBuilder
                            .ApplyFilter(query, filter.Key, filter.Value);
                    }
                }

                var totalCount = await query.CountAsync();

                var list = await query
                    .OrderByDescending(x => x.RiskMasterId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<RiskAnalysisMasterVM>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in SearchWithDynamicFilterAsync (Risk Analysis Master)");
                throw new InvalidOperationException("Failed to load Risk Analysis Master list.", ex);
            }
        }
        public static class RiskMasterstudyFilterBuilder
        {
            public static IQueryable<RiskAnalysisMaster> ApplyFilter(
                IQueryable<RiskAnalysisMaster> query,
                string field,
                object value)
            {
                if (value == null) return query;

                var val = value.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(val))
                    return query;

                switch (field)
                {
                    case "Description":
                        return query.Where(x =>
                            x.Description != null &&
                            EF.Functions.Like(x.Description, $"%{val}%"));

                    case "CreatedBy":
                        return query.Where(x =>
                            x.CreatedBy != null &&
                            EF.Functions.Like(x.CreatedBy, $"%{val}%"));

                    case "FromDate":
                        if (DateTime.TryParse(val, out var fromDate))
                            return query.Where(x =>
                                x.CreatedDate >= fromDate.Date);
                        return query;

                    case "ToDate":
                        if (DateTime.TryParse(val, out var toDate))
                            return query.Where(x =>
                                x.CreatedDate <= toDate.Date
                                    .AddDays(1)
                                    .AddTicks(-1));
                        return query;

                    default:
                        return query;
                }
            }
        }
        public async Task<RiskAnalysisMaster?> GetMasterBySlNoAsync(int RiskMasterId)
        {
            try
            {
                return await _unitOfWork.RiskAnalysisMasters.GetAsync(RiskMasterId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in GetMasterBySlNoAsync() - ContractReviewService");
                return null;
            }
        }
        public async Task<(bool CanDelete, string Message)> CanDeleteReviewMasterAsync(int RiskMasterId)
        {
            try
            {
                var RiskAnalysisMaster = await _unitOfWork.RiskAnalysisMasters
                    .GetQueryable()
                    .FirstOrDefaultAsync(s => s.RiskMasterId == RiskMasterId);

                if (RiskAnalysisMaster == null)
                    return (false, "Risk Analysis Master not found or already removed.");
                //Shankar
                var masterHeaders =
                        JsonSerializer.Deserialize<Dictionary<string, bool>>(
                            RiskAnalysisMaster.ReviewHeaders ?? "{}");

                if (masterHeaders?.Any(x => x.Value) == true)
                {
                    var description = RiskAnalysisMaster.Description?.Trim();

                    var reviewJsons = await _unitOfWork.RiskAnalysisReport
                        .GetQueryable()
                        .Where(x => !string.IsNullOrEmpty(x.RevieJson)
                                    && x.RevieJson.Contains(description))   // CHANGED: pre-filter, only reports containing this description
                        .Select(x => x.RevieJson)
                        .ToListAsync();

                    foreach (var json in reviewJsons)
                    {
                        using var doc = JsonDocument.Parse(json);

                        if (doc.RootElement.ValueKind != JsonValueKind.Array)
                            continue;

                        foreach (var element in doc.RootElement.EnumerateArray())
                        {
                            // CHANGED: skip rows where this description is not saved
                            bool descriptionSaved = element.EnumerateObject().Any(p =>
                                p.Value.ValueKind == JsonValueKind.String &&
                                string.Equals(p.Value.GetString()?.Trim(), description,
                                              StringComparison.OrdinalIgnoreCase));

                            if (!descriptionSaved)
                                continue;

                            if (!element.TryGetProperty("ReviewHeaders", out var headers))
                                continue;

                            var headersJson = headers.ValueKind == JsonValueKind.String
                                ? headers.GetString() ?? "{}"
                                : headers.GetRawText();

                            var reportHeaders =
                                JsonSerializer.Deserialize<Dictionary<string, bool>>(headersJson);

                            var usedHeader = masterHeaders?
                                .Where(x => x.Value)
                                .Select(x => x.Key)
                                .FirstOrDefault(h =>
                                    reportHeaders?.Any(r =>
                                        r.Value &&
                                        string.Equals(r.Key, h, StringComparison.OrdinalIgnoreCase)) == true);

                            if (usedHeader != null)
                            {
                                return (
                                    false,
                                    $"Cannot delete Risk Analysis Master '{RiskAnalysisMaster.Description}' because Row Header '{usedHeader}' is already used in Risk Analysis Report."
                                );
                            }
                        }
                    }
                }

                // not found in any report -> delete is allowed


                var usedIn = await _fkChecker.GetUsageTableAsync<RiskAnalysisMaster>(RiskMasterId);

                if (usedIn != null)
                    return (false, $"Cannot delete Risk Analysis Master '{RiskAnalysisMaster.Description}' because it is used in {usedIn} Screen.");

                return (true, $"Risk Analysis Master '{RiskAnalysisMaster.RiskMasterId}' can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Risk Analysis Master delete validation failed: {RiskMasterId}");
                return (false, "Unexpected error occurred while validating Risk Analysis Master.");
            }
        }
        public async Task<bool> DeleteRiskMasterByIdAsync(int RiskMasterId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Get Risk Analysis Master
                var master = await _unitOfWork.RiskAnalysisMasters
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.RiskMasterId == RiskMasterId);

                if (master == null)
                    return false;

                var description = master.Description?.Trim();

                if (string.IsNullOrWhiteSpace(description))
                    return false;

                // 2. Get all Contract Reviews
                var allReviews = await _unitOfWork.RiskAnalysisReport
                    .GetQueryable()
                    .ToListAsync();

                //3.Check whether this Master is already used
                var matchingReviews = allReviews
                    .Where(x =>
                    {
                        if (string.IsNullOrWhiteSpace(x.RevieJson))
                            return false;

                        try
                        {
                            using var document = JsonDocument.Parse(x.RevieJson);

                            var jsonData = document.RootElement;

                            return jsonData.ValueKind == JsonValueKind.Array &&
                                   jsonData.EnumerateArray().Any(item =>
                                   {
                                       if (!item.TryGetProperty(
                                               "Description",
                                               out var descriptionProperty))
                                           return false;

                                       var jsonDescription =
                                           descriptionProperty.GetString();

                                       return !string.IsNullOrWhiteSpace(jsonDescription) &&
                                              string.Equals(
                                                  jsonDescription.Trim(),
                                                  description,
                                                  StringComparison.OrdinalIgnoreCase);
                                   });
                        }
                        catch (JsonException)
                        {
                            return false;
                        }
                    })
                    .ToList();

                // 4. Dependency exists - DO NOT DELETE
                if (matchingReviews.Any())
                {
                    await transaction.RollbackAsync();

                    return false;
                }

                // 5. No dependency - delete Master
                var masterDeleted = await _unitOfWork.RiskAnalysisMasters
                    .DeleteAsync(RiskMasterId);

                if (!masterDeleted)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // 6. Save deletion
                await _unitOfWork.SaveAsync();

                // 7. Commit transaction
                await transaction.CommitAsync();

                // 8. Log successful deletion


                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _logs.LogDeveloperError(
                    ex,
                    $"Failed to delete Risk Analysis Master SlNo: {RiskMasterId}"
                );

                throw;
            }
        }
        //public async Task UpdateReviewHeadersForAllAsync(string? reviewHeaders)
        //{
        //    // NEW: block edit/delete of headers that have data
        //    var locked = await GetLockedHeadersAsync();
        //    var newNames = string.IsNullOrWhiteSpace(reviewHeaders)
        //        ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        //        : JsonSerializer.Deserialize<Dictionary<string, bool>>(reviewHeaders)!
        //              .Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

        //    foreach (var h in locked)
        //    {
        //        if (!newNames.Contains(h))
        //            throw new InvalidOperationException(
        //                $"Header '{h}' already has saved data. You cannot edit or delete it.");
        //    }
        //    // NEW END

        //    var masters = await _unitOfWork.RiskAnalysisMasters.GetAllAsync();

        //    foreach (var master in masters)
        //    {
        //        master.ReviewHeaders = reviewHeaders;
        //    }

        //    await _unitOfWork.SaveAsync();
        //}

        public async Task<List<string>> GetLockedHeadersAsync()
        {
            var locked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var reviewJsons = await _unitOfWork.RiskAnalysisReport
                .GetQueryable()
                .Where(x => !string.IsNullOrEmpty(x.RevieJson))
                .Select(x => x.RevieJson)
                .ToListAsync();

            foreach (var json in reviewJsons)
            {
                try
                {
                    using var doc = JsonDocument.Parse(json!);

                    if (doc.RootElement.ValueKind != JsonValueKind.Array)
                        continue;

                    foreach (var element in doc.RootElement.EnumerateArray())
                    {
                        if (!element.TryGetProperty("ReviewHeaders", out var headers))
                            continue;

                        // same logic as your CanDeleteReviewMasterAsync
                        var headersJson = headers.ValueKind == JsonValueKind.String
                            ? headers.GetString() ?? "{}"
                            : headers.GetRawText();

                        var reportHeaders =
                            JsonSerializer.Deserialize<Dictionary<string, bool>>(headersJson);

                        if (reportHeaders == null) continue;

                        foreach (var h in reportHeaders.Where(x => x.Value))
                            locked.Add(h.Key);
                    }
                }
                catch (JsonException) { }
            }

            return locked.ToList();


            //var locked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //var reviewJsons = await _unitOfWork.RiskAnalysisReport
            //    .GetQueryable()
            //    .Where(x => !string.IsNullOrEmpty(x.RevieJson))
            //    .Select(x => x.RevieJson)
            //    .ToListAsync();

            //foreach (var json in reviewJsons)
            //{
            //    try
            //    {
            //        using var doc = JsonDocument.Parse(json!);

            //        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            //            continue;

            //        foreach (var item in doc.RootElement.EnumerateArray())
            //        {
            //            if (!item.TryGetProperty("ReviewHeaderValues", out var values) ||
            //                values.ValueKind != JsonValueKind.Object)
            //                continue;

            //            foreach (var prop in values.EnumerateObject())
            //            {
            //                var text = prop.Value.ValueKind == JsonValueKind.String
            //                    ? prop.Value.GetString()
            //                    : prop.Value.ValueKind == JsonValueKind.Null
            //                        ? null
            //                        : prop.Value.GetRawText();

            //                if (!string.IsNullOrWhiteSpace(text))
            //                    locked.Add(prop.Name);      // this header has data
            //            }
            //        }
            //    }
            //    catch (JsonException) { }
            //}

            //return locked.ToList();
        }
        

    }
}
