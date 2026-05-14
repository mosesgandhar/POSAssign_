using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentsModel
{
    public class PaymentRequest
    {
        public string CardNumber { get; set; }
        public string Expiry { get; set; }
        public string CVV { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentResponse
    {
        public string TransactionId { get; set; }
        public string Status { get; set; }
    }

    public class PaymentStatus
    {
        public string TransactionId { get; set; }
        public string Status { get; set; }
    }

}
