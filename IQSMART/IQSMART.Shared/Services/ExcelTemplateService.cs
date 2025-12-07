using ClosedXML.Excel;
using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public class ExcelTemplateService : IExcelTemplateService
    {
        public async Task<byte[]> CreateTemplateAsync(
            string sheetName,
            string[] headers,
            IEnumerable<object>? sampleData = null,
            bool freezeHeader = true,
            XLColor? headerColor = null,
            IEnumerable<UOM>? uomList = null,
            IEnumerable<string>? categoryList = null
        )
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet(sheetName);

            int totalColumns = headers.Length;

            // 🔹 Add headers
            for (int i = 0; i < totalColumns; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            // 🔹 Header styling
            var headerRange = ws.Range(1, 1, 1, totalColumns);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Alignment.WrapText = true; // ✅ Wrap text in headers
            headerRange.Style.Fill.BackgroundColor = headerColor ?? XLColor.Yellow;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // 🔹 Optional sample data
            int row = 2;
            if (sampleData != null)
            {
                foreach (var data in sampleData)
                {
                    var props = data.GetType().GetProperties();
                    for (int col = 0; col < totalColumns && col < props.Length; col++)
                    {
                        var value = props[col].GetValue(data);

                        if (value == null)
                        {
                            ws.Cell(row, col + 1).Value = string.Empty;
                        }
                        else
                        {
                            switch (value)
                            {
                                case string s:
                                    ws.Cell(row, col + 1).Value = s;
                                    break;
                                case int iVal:
                                    ws.Cell(row, col + 1).Value = iVal;
                                    break;
                                case long lVal:
                                    ws.Cell(row, col + 1).Value = lVal;
                                    break;
                                case decimal dVal:
                                    ws.Cell(row, col + 1).Value = dVal;
                                    break;
                                case double dblVal:
                                    ws.Cell(row, col + 1).Value = dblVal;
                                    break;
                                case float fVal:
                                    ws.Cell(row, col + 1).Value = fVal;
                                    break;
                                case DateTime dt:
                                    ws.Cell(row, col + 1).Value = dt;
                                    ws.Cell(row, col + 1).Style.DateFormat.Format = "dd/MMM/yyyy";
                                    break;
                                case bool b:
                                    ws.Cell(row, col + 1).Value = b;
                                    break;
                                default:
                                    ws.Cell(row, col + 1).Value = value.ToString();
                                    break;
                            }
                        }

                        // ✅ Wrap text for each data cell
                        ws.Cell(row, col + 1).Style.Alignment.WrapText = true;
                    }
                    row++;
                }
            }

            // 🔹 Apply borders
            var firstRowsRange = ws.Range(1, 1, Math.Max(10, row - 1), totalColumns);
            firstRowsRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            firstRowsRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // 🔹 Create RefData sheet for dropdowns (UOM + Category)
            var refSheet = workbook.Worksheets.FirstOrDefault(s => s.Name == "RefData") ?? workbook.AddWorksheet("RefData");
            int refRow = 1;

            if (uomList != null && uomList.Any())
            {
                foreach (var uom in uomList.Distinct())
                {
                    refSheet.Cell(refRow, 1).Value = uom.UnitCode;
                    refRow++;
                }
                workbook.NamedRanges.Add("UOMList", refSheet.Range($"A1:A{refRow - 1}"));
            }

            if (categoryList != null && categoryList.Any())
            {
                int startRow = refRow + 1;
                int catRow = startRow;
                foreach (var cat in categoryList.Distinct())
                {
                    refSheet.Cell(catRow, 2).Value = cat;
                    catRow++;
                }
                workbook.NamedRanges.Add("CategoryList", refSheet.Range($"B{startRow}:B{catRow - 1}"));
            }

            refSheet.Visibility = XLWorksheetVisibility.VeryHidden;

            // --- Apply dropdowns based on header name ---
            for (int i = 0; i < totalColumns; i++)
            {
                string header = headers[i].Trim();

                if (string.Equals(header, "ItemType", StringComparison.OrdinalIgnoreCase))
                {
                    var allowedValues = new List<string> { "Brought-Out", "Manufacturing" };
                    var validation = ws.Range(2, i + 1, 500, i + 1).CreateDataValidation();
                    validation.List($"\"{string.Join(",", allowedValues)}\"");
                    validation.IgnoreBlanks = true;
                    validation.InCellDropdown = true;
                    validation.ShowErrorMessage = true;
                    validation.ErrorTitle = "Invalid Item Type";
                    validation.ErrorMessage = "Select 'Brought-Out' or 'Manufacturing'.";
                }
                else if (string.Equals(header, "UOM", StringComparison.OrdinalIgnoreCase) && uomList != null && uomList.Any())
                {
                    var validation = ws.Range(2, i + 1, 500, i + 1).CreateDataValidation();
                    validation.List("=UOMList");
                    validation.IgnoreBlanks = true;
                    validation.InCellDropdown = true;
                    validation.ShowErrorMessage = true;
                    validation.ErrorTitle = "Invalid UOM";
                    validation.ErrorMessage = "Select a valid UOM from the dropdown.";
                }
                else if (string.Equals(header, "Category", StringComparison.OrdinalIgnoreCase) && categoryList != null && categoryList.Any())
                {
                    var validation = ws.Range(2, i + 1, 500, i + 1).CreateDataValidation();
                    validation.List("=CategoryList");
                    validation.IgnoreBlanks = true;
                    validation.InCellDropdown = true;
                    validation.ShowErrorMessage = true;
                    validation.ErrorTitle = "Invalid Category";
                    validation.ErrorMessage = "Select a valid Category from the dropdown.";
                }
            }

            // Freeze header
            if (freezeHeader)
                ws.SheetView.FreezeRows(1);

            ws.Range(1, 1, 1, totalColumns).SetAutoFilter();
            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }

}
