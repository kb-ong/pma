using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class UpdatePaymentOptions : Message
    {
        public string PaymentOptionCode { get; set; }
        public string CurrencyCode { get; set; }
        public string UpdatedField { get; set; }
    }
}
