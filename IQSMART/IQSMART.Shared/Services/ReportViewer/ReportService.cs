using DocumentFormat.OpenXml.Bibliography;
using FastReport;
using FastReport.Data;
using FastReport.Export.PdfSimple;
using FastReport.Utils;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.Services.MultiCompanyService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services.ReportViewer
{
    public class ReportService
    {
        private readonly string _reportFolder;
        private readonly ILoggingService _logger;
        private readonly ITenantProvider _tenantProvider;
        private readonly ICommonService _commonService;

        public ReportService(ITenantProvider tenantProvider, ICommonService common)
        {
            _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
            _commonService = common;
            var tenant = _tenantProvider.GetCurrentTenant();
            string tenantFolder = tenant?.Hostname ?? "";

            // Determine report folder path
            if (IsWebEnvironment() != false)
            {
                var baseDir = AppContext.BaseDirectory;
                _reportFolder = Path.GetFullPath(
                    Path.Combine(baseDir, @"..\..\..\..\..\IQSMART\IQSMART.Shared\wwwroot\templates", tenantFolder)
                );
            }
            else
            {
                // Desktop / MAUI / console
                var baseDir = AppContext.BaseDirectory;
                _reportFolder = Path.GetFullPath(
                    Path.Combine(baseDir, @"..\..\..\..\..\IQSMART.Shared\wwwroot\templates", tenantFolder)
                );
            }
        }
        private static bool IsWebEnvironment()
        {
            try
            {

                return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
            }
            catch
            {
                return false;
            }
        }


        public async Task<byte[]> Generate_Report(int id, string fileName, string parameter, bool cancel, string ScreenName, string procedureName)
        {

            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();
                if (tenant == null || string.IsNullOrEmpty(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection not found");

                var frxFile = Path.Combine(_reportFolder, fileName);
                if (!File.Exists(frxFile))
                    throw new FileNotFoundException("Report template not found.", frxFile);

                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));
                using Report report = new Report();
                report.Load(frxFile);

                //report.SetParameterValue("CONN", tenant.ConnectionString);
                //report.SetParameterValue(parameter, id);

                //---------------------------------------------------------
                report.Dictionary.Connections[0].ConnectionString = tenant.ConnectionString;
                // ✅ Ensure stored procedures / queries are available


                TableDataSource dsCompany = report.GetDataSource($"Sp_Print_CompanyDetails") as TableDataSource;
                if (dsCompany != null)
                {
                    dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                    dsCompany.Parameters.Clear();
                    //dsCompany.Parameters.Add(new CommandParameter()
                    //{
                    //    Name = "CompanyId",
                    //    DataType = (int)DbType.String,
                    //    Value = 1
                    //});
                }

                TableDataSource dsMain = report.GetDataSource($"{procedureName}") as TableDataSource;
                if (dsMain != null)
                {
                    dsMain.SelectCommand = $"{procedureName}";
                    dsMain.Parameters.Clear();
                    dsMain.Parameters.Add(new CommandParameter()
                    {
                        Name = $"@{parameter}",
                        DataType = (int)DbType.String,
                        Value = id.ToString()
                    });

                }

                //-----------------------------------------------------------------------------------------

                // -------------------------------------------------------NoOfCopies--------
                using var ms = new MemoryStream();
                var printSettings = await _commonService.GetPrintSettingsDetailsAsync(ScreenName);

                if (printSettings.Count > 0)
                {
                    bool active = false, watermark = false;
                    bool logoRequired = false;
                    bool isoLogoRequired = false;
                    var page = report.Pages.OfType<ReportPage>().FirstOrDefault();
                    int count = 0;
                    int.TryParse(printSettings.Count.ToString(), out count);
                    int copies = 0;
                    foreach (var setting in printSettings)
                    {
                        bool.TryParse(setting.IsActive.ToString(), out active);
                        bool.TryParse(setting.WatermarkRequired.ToString(), out watermark);
                        bool.TryParse(setting.LogoRequired.ToString(), out logoRequired);
                        bool.TryParse(setting.IsoLogoRequired.ToString(), out isoLogoRequired);
                        int.TryParse(setting.NoOfCopies.ToString(), out copies);
                        if (active)
                        {
                            copies = copies == 0 ? 1 : copies;
                            for (int i = 0; i < copies; i++)
                            {
                                report.SetParameterValue("CopyName", count == 1 ? "" : setting.CopyName);
                                if (!cancel)
                                {
                                    if (watermark)
                                    {
                                        page.Watermark.Enabled = true;
                                        page.Watermark.Text = setting.WatermarkLable.ToUpper();
                                        page.Watermark.Font = new System.Drawing.Font("Times New Roman", 72, System.Drawing.FontStyle.Bold);
                                    }
                                }
                                else
                                {
                                    page.Watermark.Enabled = true;
                                    page.Watermark.Text = "CANCELLED";
                                    page.Watermark.Font = new System.Drawing.Font("Times New Roman", 72, System.Drawing.FontStyle.Bold);
                                }

                                var logoObject = report.FindObject("Logo") as FastReport.PictureObject;
                                if (logoObject != null)
                                    logoObject.Visible = logoRequired;

                                var isoLogoObject = report.FindObject("IsoLogo") as FastReport.PictureObject;
                                if (isoLogoObject != null)
                                    isoLogoObject.Visible = isoLogoRequired;

                                report.Prepare(true);
                            }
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
                await _logger.LogDeveloperError(ex, "Error in ReportService.GenerateReportAsync()");
                return null;
            }

        }



    }



}
