using ClosedXML.Excel;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public interface IExcelTemplateService
    {
        Task<byte[]> CreateTemplateAsync(
            string sheetName,
            string[] headers,
            IEnumerable<object>? sampleData = null,
            bool freezeHeader = true,
            XLColor? headerColor = null,
            IEnumerable<UOM>? uomList = null,
            IEnumerable<string>? categoryList = null);

        Task<string[]> LoadHeadings(string uploadType);

        Task<byte[]> DownloadTemplate(string uploadType);

        //Task<ExcelUploadResult<T>> UploadExcelFile<T>(IBrowserFile file, string uploadType);

        Task<HSNMaster> EnsureHsnExists(string HSN);

        Task<Dictionary<string, string>> ItemValidation(ExcelUploadVM Model);

        Task<Category> EnsureCategoryExists(string Category);

        Task<Item> GetOrCreateItemByCodeAsync(string itemCode, string itemName = null, string uom = null, string hsn = null,
                                                                    string scn = null, string itemType = null, int categorycode = 0);

        Task<List<Item>> GetItemsByCodesAsync(List<string> itemCodes);

    }
}
