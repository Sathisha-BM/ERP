using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Services.LockingInfo
{
    public interface IDbContextLock
    {
        Task WaitAsync();
        void Release();
    }
}
