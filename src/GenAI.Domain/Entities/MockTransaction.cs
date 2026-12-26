using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.Domain.Entities
{
    public  class MockTransaction
    {
        public int Id { get; set; }

        public string TransactionReference { get; set; } = string.Empty;

        public string DestinationCountry { get; set; } = string.Empty;

        public string CurrencyCode { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
