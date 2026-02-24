using AutoMapper;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.AccountsMasterProfile
{
    public class CurrencyMapping : Profile
    {
        public CurrencyMapping()
        {
            // Entity -> VM
            CreateMap<Currency, CurrencyVM>();

            // VM -> Entity
            CreateMap<CurrencyVM, Currency>();
        }
    }
}
