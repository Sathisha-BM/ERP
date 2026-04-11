using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAccountsService;
using V.SMART.Shared.Data.Master.Accounts_Module;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.BusinessLayer.BusinessService.MasterService.AccountsService
{
    public class BankService : IBankService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly HttpClient _httpClient;

        public BankService(IUnitOfWork unitOfWork, ILoggingService loggingService, CurrentUserService currentUserService, HttpClient httpClient)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Banks>> GetAllBanksAsync()
        {
            try
            {
                return (await _unitOfWork.Banks.GetAllAsync()).OrderByDescending(b => b.CreatedDate);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Failed to get all banks from service.");
                return Enumerable.Empty<Banks>();
            }
        }

        public async Task<Banks> GetBankAsync(int bankId)
        {
            try
            {
                return await _unitOfWork.Banks.GetAsync(bankId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get bank with ID {bankId}.");
                return null;
            }
        }

        public async Task<bool> IsDuplicateAccountNoAsync(string accountNo, int? bankId = null)
        {
            try
            {
                return await _unitOfWork.Banks.ExistsByNameAsync("AccountNo", accountNo?.Trim(), "BankId", bankId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error checking for duplicate account number.");
                return false;
            }
        }

        public async Task<bool> UpsertBankAsync(Banks bank)
        {
            try
            {
                // Business rule: check for duplicates
                if (await IsDuplicateAccountNoAsync(bank.AccountNo, bank.BankId == 0 ? null : bank.BankId))
                {
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "Bank", $"Attempted to create/update duplicate bank account number: {bank.AccountNo}", $"BankId: {bank.BankId}");
                    throw new InvalidOperationException("Account Number already exists.");
                }

                if (bank.BankId == 0)
                {
                    bank.CreatedBy = await _currentUserService.GetUsernameAsync();
                    bank.CreatedDate = DateTime.Now;
                    await _unitOfWork.Banks.CreateAsync(bank);
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "Bank", $"Bank Created Successfully {bank.BankName}", $"AccountNo.: {bank.AccountNo}");
                }
                else
                {
                    bank.ModifiedBy = await _currentUserService.GetUsernameAsync();
                    bank.ModifiedDate = DateTime.Now;
                    await _unitOfWork.Banks.UpdateAsync(bank);
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "Bank", $"Bank Updated Successfully {bank.BankName}", $"AccountNo.: {bank.AccountNo}");
                }

                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error during bank upsert for AccountNo: {bank.AccountNo}");
                throw;
            }
        }

        public async Task<bool> DeleteBankAsync(int bankId)
        {
            try
            {
                var bank = await _unitOfWork.Banks.GetAsync(bankId);
                if (bank == null) return false;

                var deleted = await _unitOfWork.Banks.DeleteAsync(bankId);
                if (deleted)
                {
                    await _unitOfWork.SaveAsync();
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "BankList", $"Bank Deleted successfully. {bank.BankName}", $"Bank AccountNo.:{bank.AccountNo}");
                }
                return deleted;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error deleting bank with ID {bankId}.");
                return false;
            }
        }

        public async Task<BankDetailsResponse> GetIfscDetailsAsync(string ifscCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ifscCode) || !IsValidIfscFormat(ifscCode))
                {
                    return null;
                }
                return await _httpClient.GetFromJsonAsync<BankDetailsResponse>($"https://ifsc.razorpay.com/{ifscCode}");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching IFSC details for code: {ifscCode}");
                return null;
            }
        }

        private bool IsValidIfscFormat(string ifsc)
        {
            if (string.IsNullOrWhiteSpace(ifsc)) return false;
            var regex = new System.Text.RegularExpressions.Regex("^[A-Za-z]{4}0[A-Za-z0-9]{6}$");
            return regex.IsMatch(ifsc.Trim());
        }
    }
}
