using ClosedXML.Excel;
using V.SMART.Shared.Services;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class ExcelExportService
{
    private readonly ILoggingService _logger;

    public ExcelExportService(ILoggingService logger)
    {
        _logger = logger;
    }

    public byte[] ExportListToExcel<T>(List<T> dataList, string sheetName = "Sheet1", params object[] Name1)
    {
        try
        {
            var dataTable = ToDataTable(dataList);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(dataTable, sheetName);

                //---------------------------------------------------------------------------
                //To lock Required columns in Excel sheet
                if (Name1 != null && Name1.Length > 0)
                {
                    
                    worksheet.Cells().Style.Protection.SetLocked(false);

                    var headerRow = worksheet.Row(1);

                    foreach (var colNameObj in Name1)
                    {
                        string colNameStr = Convert.ToString(colNameObj)?.Trim() ?? string.Empty;
                        if (string.IsNullOrEmpty(colNameStr)) continue;

                        var headerCell = headerRow.Cells() .FirstOrDefault(c => string.Equals(c.GetString().Trim(), colNameStr.ToString().Trim(), StringComparison.OrdinalIgnoreCase));

                        if (headerCell == null) continue;
                        int colIndex = headerCell.Address.ColumnNumber;

                        worksheet.Column(colIndex).Cells().Style.Protection.SetLocked(true);
                    }
                    var protection = worksheet.Protect("Admin@123");
                    protection.AllowedElements = XLSheetProtectionElements.FormatColumns
                                               | XLSheetProtectionElements.SelectLockedCells
                                               | XLSheetProtectionElements.SelectUnlockedCells;
                    
                }
                ///----------------------------------------------------------------------------

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDeveloperError(ex, "Error in ExcelExportService on ExportListToExcel method");
            return null;
        }
    }

    private DataTable ToDataTable<T>(List<T> items)
    {
        try
        {
            var table = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (var item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }
                table.Rows.Add(values);
            }

            return table;
        }
        catch (Exception ex)
        {
            _logger.LogDeveloperError(ex, "Error in ExcelExportService on ToDataTable method");
            return null;
        }
    }


}
