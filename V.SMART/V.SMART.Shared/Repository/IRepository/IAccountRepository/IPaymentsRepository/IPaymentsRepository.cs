using IQSMART.Shared.Data.AccountsModule;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Repository.IRepository;

namespace IQSMART.Shared.Repository.IRepository.IAccountRepository.IPaymentsRepository
{
    public interface IPaymentsRepository : IRepository<Payments>
    {

    }
    public interface IAdvaceadjustmentRepository : IRepository<Advaceadjustment>
    {

    }
    public interface IReceiptsRepository : IRepository<Receipts>
    {

    }
}

