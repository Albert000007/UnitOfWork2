using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ITransactionRepository transactionRepository { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollBackAsync();

    }
}
