using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba4.Core.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public DateTime DateTransaction { get; set; }

        public decimal TotalAmount { get; set; }

        public virtual ICollection<TransactionDetail> TransactionDetails { get; set; } = new List<TransactionDetail>();
    }
}
