using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.DTOs
{
    public class TransactionResponseDetailDto
    {
        public int DetailId { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }
}
