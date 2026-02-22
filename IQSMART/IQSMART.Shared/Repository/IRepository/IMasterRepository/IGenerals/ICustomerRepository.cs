using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetCustomerWithAllRelatedDataAsync(int id);
        //Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);

        //Task<List<Customer>> InstantSearchCustomersAsync(CustomerVM search);
    }
}
