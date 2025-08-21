using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.DTOs
{
    public class TransactionResponseDto
    {
        public int TransactionId { get; set; }
        public DateTime DateTransaction { get; set; }
        public decimal Amount { get; set; }
        public IEnumerable<TransactionResponseDetailDto> detail { get; set; }
    }
}
