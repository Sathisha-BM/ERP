using DocumentFormat.OpenXml.Bibliography;
using FastReport;
using FastReport.Data;
using FastReport.Export.PdfSimple;
using FastReport.Table;
using FastReport.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISettingsService;
using V.SMART.Shared.Services.MultiCompanyService;

namespace V.SMART.Shared.Services.ReportViewer
{
    public class ReportService
    {
        private readonly string _reportFolder;
        private readonly ILoggingService _logger;
        private readonly ITenantProvider _tenantProvider;
        private readonly ICommonService _commonService;
        private readonly ISalaryHeadPrintSettingService _salaryHeadPrintSettingService;
        private readonly DigitalSignatureService _DigitalSignatureService;

        public ReportService(ITenantProvider tenantProvider,ICommonService common, 
            IPathProvider pathProvider,ILoggingService logger, 
            ISalaryHeadPrintSettingService salaryHeadPrintSettingService, DigitalSignatureService DigitalSignatureService)
        {
            _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
            _commonService = common ?? throw new ArgumentNullException(nameof(common));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _salaryHeadPrintSettingService = salaryHeadPrintSettingService;
            // ✅ IMPORTANT: Assign report folder
            _reportFolder = pathProvider?.GetReportTemplatePath()
                ?? throw new ArgumentNullException(nameof(pathProvider));
            _DigitalSignatureService = DigitalSignatureService ?? throw new ArgumentNullException(nameof(DigitalSignatureService));
        }

        public async Task<byte[]> Generate_Report(int id,string fileName,string parameter, bool cancel, string screenName,string procedureName)
        {
            try
            {
                string certificate = null;
                // Tenant Validation
                var tenant = _tenantProvider.GetCurrentTenant();
                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection is not configured.");

                // File Path Check
                string tenantFolder = tenant.Hostname ?? "default";
                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);

                    if (!File.Exists(frxFile))
                        throw new InvalidOperationException($"Report template '{fileName}' does not exist in tenant or default folder.");
                }

                // Register FastReport Connection
                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new Report();
                report.Load(frxFile);

                // DB Connection Check
                if (report.Dictionary.Connections.Count == 0)
                    throw new InvalidOperationException("Database connection is missing in report template.");

                report.Dictionary.Connections[0].ConnectionString = tenant.ConnectionString;

                // Company Details Check  
                if (report.GetDataSource("Sp_Print_CompanyDetails") is not TableDataSource dsCompany)
                    throw new InvalidOperationException("Company Details data source is not available in report.");

                dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                dsCompany.Parameters.Clear();

                //Stored Procedure Check
                if (report.GetDataSource(procedureName) is not TableDataSource dsMain)
                    throw new InvalidOperationException($"Stored procedure '{procedureName}' is not mapped in report.");

                dsMain.SelectCommand = procedureName;
                dsMain.Parameters.Clear();

                dsMain.Parameters.Add(new CommandParameter()
                {
                    Name = $"@{parameter}",
                    DataType = (int)DbType.String,
                    Value = id.ToString()
                });


                ///for digital signature required parameters 
                var certificateParameter = report.Parameters.FindByName("Certificate");
                if (certificateParameter != null)
                {
                    bool degitalsignEnable = await _commonService.IsEnabledAsync("DigitalSignatureEnable");

                    if (degitalsignEnable && certificateParameter != null)
                    {

                        certificate = await _DigitalSignatureService.Cetificatereturnasync();

                    }

                    if (certificateParameter != null)
                    {
                        report.SetParameterValue("Certificate", certificate);
                    } 
                }
                //---------------------------------------------------------


                using var ms = new MemoryStream();

                // Print Settings Check
                var printSettings = await _commonService.GetPrintSettingsDetailsAsync(screenName);

                var page = report.Pages.OfType<ReportPage>().FirstOrDefault();

                page.Watermark.Enabled = true;

                if (printSettings != null && printSettings.Count > 0 && page != null)
                {
                    int totalSettings = printSettings.Count;

                    foreach (var setting in printSettings)
                    {
                        bool active = Convert.ToBoolean(setting.IsActive);
                        bool watermark = Convert.ToBoolean(setting.WatermarkRequired);
                        bool logoRequired = Convert.ToBoolean(setting.LogoRequired);
                        bool isoLogoRequired = Convert.ToBoolean(setting.IsoLogoRequired);
                        int copies = Convert.ToInt32(setting.NoOfCopies);
                        copies = copies == 0 ? 1 : copies;

                        if (!active) continue;

                        for (int i = 0; i < copies; i++)
                        {


                            report.SetParameterValue("CopyName",
                                totalSettings == 1 ? "" : setting.CopyName);

                            // Watermark
                            if (cancel)
                            {
                                page.Watermark.Enabled = true;
                                page.Watermark.Text = "CANCELLED";
                            }
                            else if (watermark)
                            {
                                page.Watermark.Enabled = true;
                                page.Watermark.Text = setting.WatermarkLable?.ToUpper();
                            }
                            else
                            {
                                page.Watermark.Enabled = true;
                            }

                            page.Watermark.Font = new Font("Times New Roman", 72, FontStyle.Bold);

                            // Logos
                            if (report.FindObject("Logo") is FastReport.PictureObject logo)
                                logo.Visible = logoRequired;

                            if (report.FindObject("IsoLogo") is FastReport.PictureObject isoLogo)
                                isoLogo.Visible = isoLogoRequired;


                            //POOJA 21/09/26 for IFTP 
                            // Row1
                            var value1 = report.GetColumnValue("Sp_Print_MfgInv.DiscountAmount");
                            decimal amount1 = 0;
                            if (value1 != null)
                                decimal.TryParse(value1.ToString(), out amount1);

                            var row1 = report.FindObject("Row1") as FastReport.Table.TableRow;
                            if (row1 != null)
                                row1.Visible = amount1 > 0;


                            // Row3
                            var value3 = report.GetColumnValue("Sp_Print_MfgInv.PackAmount");
                            decimal amount3 = 0;
                            if (value3 != null)
                                decimal.TryParse(value3.ToString(), out amount3);

                            var row3 = report.FindObject("Row3") as FastReport.Table.TableRow;
                            if (row3 != null)
                                row3.Visible = amount3 > 0;


                            // Row4
                            var value4 = report.GetColumnValue("Sp_Print_MfgInv.InsuranceAmount");
                            decimal amount4 = 0;
                            if (value4 != null)
                                decimal.TryParse(value4.ToString(), out amount4);

                            var row4 = report.FindObject("Row4") as FastReport.Table.TableRow;
                            if (row4 != null)
                                row4.Visible = amount4 > 0;


                            // Row6
                            var value6 = report.GetColumnValue("Sp_Print_MfgInv.FreightCharges");
                            decimal amount6 = 0;
                            if (value6 != null)
                                decimal.TryParse(value6.ToString(), out amount6);

                            var row6 = report.FindObject("Row6") as FastReport.Table.TableRow;
                            if (row6 != null)
                                row6.Visible = amount6 > 0;


                            // Row7 - CGST
                            var value7 = report.GetColumnValue("Sp_Print_MfgInv.TotalCGSTAmount");

                            decimal amount7 = 0;

                            if (value7 != null)
                            {
                                decimal.TryParse(value7.ToString(), out amount7);
                            }

                            var row7 = report.FindObject("Row7") as FastReport.Table.TableRow;

                            if (row7 != null)
                            {
                                row7.Visible = amount7 > 0;
                            }


                            // Row8 - SGST
                            var value8 = report.GetColumnValue("Sp_Print_MfgInv.TotalSGSTAmount");

                            decimal amount8 = 0;

                            if (value8 != null)
                            {
                                decimal.TryParse(value8.ToString(), out amount8);
                            }

                            var row8 = report.FindObject("Row8") as FastReport.Table.TableRow;

                            if (row8 != null)
                            {
                                row8.Visible = amount8 > 0;
                            }


                            // Row9 - IGST
                            var value9 = report.GetColumnValue("Sp_Print_MfgInv.TotalIGSTAmount");

                            decimal amount9 = 0;

                            if (value9 != null)
                            {
                                decimal.TryParse(value9.ToString(), out amount9);
                            }

                            var row9 = report.FindObject("Row9") as FastReport.Table.TableRow;

                            if (row9 != null)
                            {
                                row9.Visible = amount9 > 0;
                            }


                            // Row10
                            var value10 = report.GetColumnValue("Sp_Print_MfgInv.OtherCharges");
                            decimal amount10 = 0;
                            if (value10 != null)
                                decimal.TryParse(value10.ToString(), out amount10);

                            var row10 = report.FindObject("Row10") as FastReport.Table.TableRow;
                            if (row10 != null)
                                row10.Visible = amount10 > 0;

                            //Pooja
                            //POOJA 21/09/26 for IFTP


                            report.Prepare(true);
                        }
                    }
                }
                else
                {
                    report.Prepare(true);
                }

                report.Export(new PDFSimpleExport(), ms);
                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(ex, "Error in ReportService.Generate_Report()");
                throw;
            }
        }

        public async Task<byte[]> GenerateSalarySlipSingleReport(int id, string fileName, string parameter, bool cancel, string screenName, string procedureName)
        {
            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();

                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection is not configured.");

                string tenantFolder = tenant.Hostname ?? "default";

                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);

                    if (!File.Exists(frxFile))
                        throw new Exception($"Report {fileName} not found.");
                }

                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new Report();

                report.Load(frxFile);

                report.Dictionary.Connections[0].ConnectionString =
                    tenant.ConnectionString;

                var dsCompany =
                    report.GetDataSource("Sp_Print_CompanyDetails") as TableDataSource;

                dsCompany.SelectCommand = "Sp_Print_CompanyDetails";

                var dsMain =
                    report.GetDataSource(procedureName) as TableDataSource;

                dsMain.SelectCommand = procedureName;

                dsMain.Parameters.Clear();

                dsMain.Parameters.Add(new CommandParameter()
                {
                    Name = $"@{parameter}",
                    DataType = (int)DbType.String,
                    Value = id.ToString()
                });

                //--------------------------------------------------
                // SALARY HEAD SETTINGS
                //--------------------------------------------------

                var salaryHeads =
                    await _salaryHeadPrintSettingService
                        .GetAllSalaryPrintHeadSettingsAsync();

                foreach (var item in salaryHeads)
                {
                    string fieldName = item.FieldName
                        .Replace(" ", "")
                        .Replace(".", "")
                        .Replace("-", "");

                    // Change label
                    var lbl = report.FindObject("txt" + fieldName) as FastReport.TextObject;
                    if (lbl != null)
                    {
                        lbl.Text = item.PrintName;
                    }

                    // Get table
                    var table = report.FindObject("tblEarnings") as TableObject;

                    if (table != null)
                    {
                        foreach (TableRow row in table.Rows)
                        {
                            if (row.Name == "row" + fieldName)
                            {
                                row.Height = item.IsPrint ? row.Height : 0;
                                break;
                            }
                        }
                    }

                    // ---------------- Deduction Table ----------------
                    var deductionTable = report.FindObject("tblDeductions") as TableObject;

                    if (deductionTable != null)
                    {
                        foreach (TableRow row in deductionTable.Rows)
                        {
                            if (row.Name == "row" + fieldName)
                            {
                                row.Height = item.IsPrint ? row.Height : 0;
                                break;
                            }
                        }
                    }
                }

                //--------------------------------------------------

                report.Prepare();

                using MemoryStream ms = new();

                report.Export(new PDFSimpleExport(), ms);

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(
                    ex,
                    "Error in GenerateSalarySlipReport()");

                throw;
            }
        }

        public async Task<byte[]> GenerateSalarySlipMultipleReport(int id, int salMonth, int salYear, string fileName, bool cancel, string screenName, string procedureName)
        {
            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();

                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection is not configured.");

                string tenantFolder = tenant.Hostname ?? "default";

                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);

                    if (!File.Exists(frxFile))
                        throw new Exception($"Report {fileName} not found.");
                }

                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new Report();

                report.Load(frxFile);

                report.Dictionary.Connections[0].ConnectionString =
                    tenant.ConnectionString;

                // Company Details
                var dsCompany =
                    report.GetDataSource("Sp_Print_CompanyDetails") as TableDataSource;

                dsCompany.SelectCommand = "Sp_Print_CompanyDetails";

                // Main Data Source
                var dsMain =
                    report.GetDataSource(procedureName) as TableDataSource;

                dsMain.SelectCommand = procedureName;

                dsMain.Parameters.Clear();

                // -------------------------------
                // Single Salary Slip
                // -------------------------------
                if (procedureName == "Sp_Print_Salary")
                {
                    dsMain.Parameters.Add(new CommandParameter()
                    {
                        Name = "@RowId",
                        DataType = (int)DbType.String,
                        Value = id
                    });
                }

                // -------------------------------
                // Multiple Salary Slip
                // -------------------------------
                else if (procedureName == "Sp_Print_Salary_Multiple")
                {
                    dsMain.Parameters.Add(new CommandParameter()
                    {
                        Name = "@SalMonth",
                        DataType = (int)DbType.String,
                        Value = salMonth
                    });

                    dsMain.Parameters.Add(new CommandParameter()
                    {
                        Name = "@SalYear",
                        DataType = (int)DbType.String,
                        Value = salYear
                    });
                }

                //------------------------------------------
                // Salary Head Print Settings
                //------------------------------------------

                var salaryHeads =
                    await _salaryHeadPrintSettingService
                        .GetAllSalaryPrintHeadSettingsAsync();

                foreach (var item in salaryHeads)
                {
                    string fieldName = item.FieldName
                        .Replace(" ", "")
                        .Replace(".", "")
                        .Replace("-", "");

                    // Change Label
                    var lbl = report.FindObject("txt" + fieldName) as TextObject;

                    if (lbl != null)
                    {
                        lbl.Text = item.PrintName;
                    }

                    // Earnings Table
                    var earningsTable =
                        report.FindObject("tblEarnings") as TableObject;

                    if (earningsTable != null)
                    {
                        foreach (TableRow row in earningsTable.Rows)
                        {
                            if (row.Name == "row" + fieldName)
                            {
                                row.Height = item.IsPrint ? row.Height : 0;
                                break;
                            }
                        }
                    }

                    // Deduction Table
                    var deductionTable =
                        report.FindObject("tblDeductions") as TableObject;

                    if (deductionTable != null)
                    {
                        foreach (TableRow row in deductionTable.Rows)
                        {
                            if (row.Name == "row" + fieldName)
                            {
                                row.Height = item.IsPrint ? row.Height : 0;
                                break;
                            }
                        }
                    }
                }

                //------------------------------------------

                report.Prepare();

                using MemoryStream ms = new();

                report.Export(new PDFSimpleExport(), ms);

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(
                    ex,
                    "Error in GenerateSalarySlipReport()");

                throw;
            }
        }

        public async Task<byte[]> Generate_Attendance_Report(int year, int monthId, int weekNo, string fileName, string procedureName)
        {
            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();

                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection is not configured.");

                string tenantFolder = tenant.Hostname ?? "default";

                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);

                    if (!File.Exists(frxFile))
                        throw new InvalidOperationException(
                            $"Report template '{fileName}' does not exist.");
                }

                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new();

                report.Load(frxFile);

                if (report.Dictionary.Connections.Count == 0)
                    throw new InvalidOperationException(
                        "Database connection is missing in report template.");

                report.Dictionary.Connections[0].ConnectionString =
                    tenant.ConnectionString;

                // Company Details
                if (report.GetDataSource("Sp_Print_CompanyDetails")
                    is TableDataSource dsCompany)
                {
                    dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                    dsCompany.Parameters.Clear();
                }

                // Attendance Datasource
                if (report.GetDataSource(procedureName)
                    is not TableDataSource dsAttendance)
                {
                    throw new InvalidOperationException(
                        $"Stored procedure '{procedureName}' is not mapped in report.");
                }

                dsAttendance.SelectCommand = procedureName;

                //Sathish
                dsAttendance.SelectCommand = procedureName;
                if (procedureName == "Sp_GetEmployeeWiseSalary")
                {
                    foreach (CommandParameter p in dsAttendance.Parameters)
                    {
                        if (p.Name == "@SalYear")
                            p.Value = year;

                        else if (p.Name == "@SalMonth")
                            p.Value = monthId;
                    }
                }
                else
                {
                    foreach (CommandParameter p in dsAttendance.Parameters)
                    {
                        if (p.Name == "@Year")
                            p.Value = year;

                        else if (p.Name == "@MonthId")
                            p.Value = monthId;

                        else if (p.Name == "@WeekNo")
                            p.Value = weekNo;
                    }
                }
                report.Dictionary.UpdateRelations();

                using var ms = new MemoryStream();

                report.Prepare();

                report.Export(new PDFSimpleExport(), ms);

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(ex, "Error in ReportService.Generate_Attendance_Report()");
                throw;
            }
        }
         // For Purchase enquiry Screen
        public async Task<byte[]> Generate_Report(int id,int VendCode, string fileName, string parameterId, string parameterVCode, bool cancel, string screenName,string procedureName)
        {
            try
            {
                // Tenant Validation
                var tenant = _tenantProvider.GetCurrentTenant();
                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection is not configured.");

                // File Path Check
                string tenantFolder = tenant.Hostname ?? "default";
                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);

                    if (!File.Exists(frxFile))
                        throw new InvalidOperationException($"Report template '{fileName}' does not exist in tenant or default folder.");
                }

                // Register FastReport Connection
                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new Report();
                report.Load(frxFile);

                // DB Connection Check
                if (report.Dictionary.Connections.Count == 0)
                    throw new InvalidOperationException("Database connection is missing in report template.");

                report.Dictionary.Connections[0].ConnectionString = tenant.ConnectionString;

                // Company Details Check
                if (report.GetDataSource("Sp_Print_CompanyDetails") is not TableDataSource dsCompany)
                    throw new InvalidOperationException("Company Details data source is not available in report.");

                dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                dsCompany.Parameters.Clear();

                //Stored Procedure Check
                if (report.GetDataSource(procedureName) is not TableDataSource dsMain)
                    throw new InvalidOperationException($"Stored procedure '{procedureName}' is not mapped in report.");

                dsMain.SelectCommand = procedureName;
                dsMain.Parameters.Clear();

                dsMain.Parameters.Add(new CommandParameter()
                {
                    Name = $"@{parameterId}",
                    DataType = (int)DbType.String,
                    Value = id.ToString()
                });
                dsMain.Parameters.Add(new CommandParameter()
                {
                    Name = $"@{parameterVCode}",
                    DataType = (int)DbType.String,
                    Value = VendCode.ToString()
                });


                using var ms = new MemoryStream();

                // Print Settings Check
                var printSettings = await _commonService.GetPrintSettingsDetailsAsync(screenName);

                var page = report.Pages.OfType<ReportPage>().FirstOrDefault();

                if (printSettings != null && printSettings.Count > 0 && page != null)
                {
                    int totalSettings = printSettings.Count;

                    foreach (var setting in printSettings)
                    {
                        bool active = Convert.ToBoolean(setting.IsActive);
                        bool watermark = Convert.ToBoolean(setting.WatermarkRequired);
                        bool logoRequired = Convert.ToBoolean(setting.LogoRequired);
                        bool isoLogoRequired = Convert.ToBoolean(setting.IsoLogoRequired);
                        int copies = Convert.ToInt32(setting.NoOfCopies);
                        copies = copies == 0 ? 1 : copies;

                        if (!active) continue;

                        for (int i = 0; i < copies; i++)
                        {


                            report.SetParameterValue("CopyName",
                                totalSettings == 1 ? "" : setting.CopyName);

                            // Watermark
                            if (cancel)
                            {
                                page.Watermark.Enabled = true;
                                page.Watermark.Text = "CANCELLED";
                            }
                            else if (watermark)
                            {
                                page.Watermark.Enabled = true;
                                page.Watermark.Text = setting.WatermarkLable?.ToUpper();
                            }
                            else
                            {
                                page.Watermark.Enabled = false;
                            }

                            page.Watermark.Font = new Font("Times New Roman", 72, FontStyle.Bold);

                            // Logos
                            if (report.FindObject("Logo") is FastReport.PictureObject logo)
                                logo.Visible = logoRequired;

                            if (report.FindObject("IsoLogo") is FastReport.PictureObject isoLogo)
                                isoLogo.Visible = isoLogoRequired;

                            report.Prepare(true);
                        }
                    }
                }
                else
                {
                    report.Prepare(true);
                }

                report.Export(new PDFSimpleExport(), ms);
                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(ex, "Error in ReportService.Generate_Report()");
                throw;
            }
        }

        public async Task<byte[]> Generate_Pending_Bills_Report(string billType, DateTime fromDate, DateTime toDate, string fileName, string procedureName)
        {
            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();

                if (tenant == null || string.IsNullOrWhiteSpace(tenant.ConnectionString))
                    throw new InvalidOperationException(
                        "Tenant connection is not configured.");

                string tenantFolder = tenant.Hostname ?? "default";

                string frxFile = Path.Combine(
                    _reportFolder,
                    tenantFolder,
                    fileName);

                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(
                        _reportFolder,
                        "default",
                        fileName);

                    if (!File.Exists(frxFile))
                        throw new InvalidOperationException(
                            $"Report template '{fileName}' does not exist.");
                }

                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new();

                report.Load(frxFile);

                if (report.Dictionary.Connections.Count == 0)
                    throw new InvalidOperationException(
                        "Database connection is missing in report template.");

                report.Dictionary.Connections[0].ConnectionString =
                    tenant.ConnectionString;

                // Company Details
                if (report.GetDataSource("Sp_Print_CompanyDetails")
                    is TableDataSource dsCompany)
                {
                    dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                    dsCompany.Parameters.Clear();
                }

                // Pending Bills Datasource
                if (report.GetDataSource(procedureName)
                    is not TableDataSource dsPendingBills)
                {
                    throw new InvalidOperationException(
                        $"Stored procedure '{procedureName}' is not mapped in report.");
                }

                dsPendingBills.SelectCommand = procedureName;

                // Stored Procedure Parameters
                foreach (CommandParameter p in dsPendingBills.Parameters)
                {
                    if (p.Name == "@BillType")
                    {
                        p.Value = string.IsNullOrWhiteSpace(billType)
                            ? DBNull.Value
                            : billType;
                    }
                    else if (p.Name == "@FromDate")
                    {
                        p.Value = fromDate.Date;
                    }
                    else if (p.Name == "@ToDate")
                    {
                        p.Value = toDate.Date;
                    }
                }

                report.Dictionary.UpdateRelations();

                using var ms = new MemoryStream();

                report.Prepare();

                report.Export(new PDFSimpleExport(), ms);

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                await _logger.LogDeveloperError(ex, "Error in ReportService.Generate_Pending_Bills_Report()");
                throw;
            }
        }



    }

}
