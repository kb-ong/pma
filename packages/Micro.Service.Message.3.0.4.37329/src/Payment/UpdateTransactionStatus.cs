using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class UpdateTransactionStatus : Message
    {
        /// <summary>
        /// MerchantCode is represent BuCode or BusinessUnit
        /// example FUN88, TLC, RB88, JBO, BETWAY
        /// </summary>
        public string MerchantCode { get; set; }
        public string MemberCode { get; set; }
        public string TransactionId { get; set; }
        public string TransactionType { get; set; }
        public string CurrencyCode { get; set; }
        public int MethodId { get; set; }
        public string MethodName { get; set; }
        public int CurrentStatus { get; set; }
        public int UpdatedStatus { get; set; }
    }
}
