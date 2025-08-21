using Microsoft.EntityFrameworkCore;
using Prueba3.Infrastructure.Data.Context;
using Prueba4.Core.Interfaces;
using Prueba4.Core.Models;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Infrastructure.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;
        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateTransactionAsync(Transaction transaction)
        {
          await  _context.AddAsync(transaction);
        }

        public async Task<Transaction> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .Include(t => t.TransactionDetails)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

        }
    }
}
