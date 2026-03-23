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
using System.Drawing;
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

        public ReportService(
            ITenantProvider tenantProvider,
            ICommonService common,
            IPathProvider pathProvider,
            ILoggingService logger
        )
        {
            _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
            _commonService = common ?? throw new ArgumentNullException(nameof(common));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // ✅ IMPORTANT: Assign report folder
            _reportFolder = pathProvider?.GetReportTemplatePath()
                ?? throw new ArgumentNullException(nameof(pathProvider));
        }

        public async Task<byte[]> Generate_Report(
            int id,
            string fileName,
            string parameter,
            bool cancel,
            string screenName,
            string procedureName)
        {
            try
            {
                // ✅ Tenant validation
                var tenant = _tenantProvider.GetCurrentTenant();
                if (tenant == null || string.IsNullOrEmpty(tenant.ConnectionString))
                    throw new InvalidOperationException("Tenant connection not found");

                // ✅ Multi-tenant folder support
                string tenantFolder = tenant?.Hostname ?? "default";

                string frxFile = Path.Combine(_reportFolder, tenantFolder, fileName);

                // ✅ Fallback to default
                if (!File.Exists(frxFile))
                {
                    frxFile = Path.Combine(_reportFolder, "default", fileName);
                }

                if (!File.Exists(frxFile))
                    throw new FileNotFoundException("Report template not found.", frxFile);

                // ✅ FastReport setup
                RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

                using Report report = new Report();
                report.Load(frxFile);

                // ✅ Set DB connection
                if (report.Dictionary.Connections.Count > 0)
                    report.Dictionary.Connections[0].ConnectionString = tenant.ConnectionString;

                // ✅ Company Details SP
                if (report.GetDataSource("Sp_Print_CompanyDetails") is TableDataSource dsCompany)
                {
                    dsCompany.SelectCommand = "Sp_Print_CompanyDetails";
                    dsCompany.Parameters.Clear();
                }

                // ✅ Main SP
                if (report.GetDataSource(procedureName) is TableDataSource dsMain)
                {
                    dsMain.SelectCommand = procedureName;
                    dsMain.Parameters.Clear();

                    dsMain.Parameters.Add(new CommandParameter()
                    {
                        Name = $"@{parameter}",
                        DataType = (int)DbType.String,
                        Value = id.ToString()
                    });
                }

                using var ms = new MemoryStream();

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

                            // ✅ Watermark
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

                            // ✅ Logos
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
                return null;
            }
        }
    }

}
