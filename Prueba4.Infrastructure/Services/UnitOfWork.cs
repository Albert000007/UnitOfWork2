using Microsoft.EntityFrameworkCore.Storage;
using Prueba3.Infrastructure.Data.Context;
using Prueba4.Core.Interfaces;
using Prueba4.Infrastructure.Repository;

namespace Prueba4.Infrastructure.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        public ITransactionRepository transactionRepository { get; }
        private readonly AppDbContext _context;
        private IDbContextTransaction _transaction;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            transactionRepository = new TransactionRepository(_context);
        }
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if(_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }

        public void Dispose()
        {
            if(_transaction != null)
            {
                _transaction.DisposeAsync();
            }
        }

        public async Task RollBackAsync()
        {
            if(_transaction != null)
            {
               await _transaction.RollbackAsync();
            }
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
