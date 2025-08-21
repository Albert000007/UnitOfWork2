using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.DTOs
{
    public class CreateTransactionDto
    {
        public decimal TotalAmount { get; set; }
        public DateTime DateTransaction { get; set; }

        public List<TransactionDetailDto> Detail { get; set; }
    }
}
