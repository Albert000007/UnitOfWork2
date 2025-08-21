using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.Models
{
    public class TransactionDetail
    {
        public int DetailId { get; set; }

        public int TransactionId { get; set; }

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        public virtual Transaction Transaction { get; set; } = null!;
    }
}
