using Prueba4.Core.DTOs;
using Prueba4.Core.Interfaces;
using Prueba4.Core.Models;

namespace Prueba4.Core.Services
{
    public class TransactionServices 
    {
        private readonly IUnitOfWork _unitOfWork;
        public TransactionServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task CreateTransactionAsync(CreateTransactionDto tdo)
        {
            try
            {
                var transaction = new Transaction
                {

                    DateTransaction = tdo.DateTransaction,
                    TotalAmount = tdo.TotalAmount,
                    TransactionDetails = tdo.Detail.Select(td => new TransactionDetail
                    {
                        Amount = td.Amount,
                        Description = td.Description
                    }).ToList()
                };


               await _unitOfWork.BeginTransactionAsync();

               await _unitOfWork.transactionRepository.CreateTransactionAsync(transaction);

               await _unitOfWork.SaveChangesAsync();
               await _unitOfWork.CommitAsync();
            }
            catch
            {
               await _unitOfWork.RollBackAsync();
                throw;
            }
        }

        public async Task<TransactionResponseDto> GetTransactionByIdAsync(int id)
        {
            var transactionResponse = new TransactionResponseDto();
            var transaction = await _unitOfWork.transactionRepository.GetTransactionByIdAsync(id);

            return transactionResponse;

        }
    }
}
