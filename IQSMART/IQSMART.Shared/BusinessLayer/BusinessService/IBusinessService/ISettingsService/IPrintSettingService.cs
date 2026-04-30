using IQSMART.Shared.Data.GeneralSettingsMaster;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISettingsService
{
    public interface IPrintSettingService
    {
        #region loding screens
        Task<List<Screens?>> GetScreenDetailsAsync();
        Task<IEnumerable<PrintSetting>> GetPrintSettingByScreenName(string screenName);
        Task<IEnumerable<PrintSetting>> UpsertPrintSettingAsync(IEnumerable<PrintSetting> settings);
        Task ToDeleteByIdAsync(int Id);

        Task<List<ScreensVM>> GetScreenPrintSettings();

        Task SaveScreenPrintSettings(List<ScreensVM> list);
        #endregion
    }

}
