using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IFishMealOilFinalAnalysisReportService
    {

        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        Task<FishMealOilFinalAnalysisReportVM?> GetByIdAsync(int id);

        Task<bool> SaveAsync(
            FishMealOilFinalAnalysisReportVM model, int screenCode);


       

        Task<List<FishMealOilFinalAnalysisReportVM>> GetAllAsync();

        Task<(bool CanDelete, string Message)> CanDeleteAsync(int reportId, int screenCode);

        Task<bool> DeleteAsync(int reportId,int screenCode);

        Task<string> GetNextFARNoAsync();


        Task<List<FishMealOilFinalAnalysisReportVM>> GetAvailableLotsAsync();

        Task<FishMealOilFinalAnalysisReportVM> GetFishOilBatchNumbersAsync(string lotno);
    }
}
