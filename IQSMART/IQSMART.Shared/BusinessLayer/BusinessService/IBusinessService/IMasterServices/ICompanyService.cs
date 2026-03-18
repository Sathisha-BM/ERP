using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices
{
    public interface ICompanyService
    {
        Task<Companydetails> GetCompanyDetailsAsync();
        Task<(bool success, string message)> UpsertCompanyAsync(Companydetails company);
        Task<BankDetailsResponse> GetBankDetailsByIFSCAsync(string ifscCode);
        Task<(bool success, string filePath, string fileUrl)> UploadFileAsync(IBrowserFile file, string target, long maxFileSize);
        Task<(bool success, string message)> DeleteFileAsync(string path);

        Task<(bool success, string message)> UpdateEwayUserAsync(Companydetails company);
    }
}
