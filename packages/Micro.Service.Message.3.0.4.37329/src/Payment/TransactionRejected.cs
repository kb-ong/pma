using System;

namespace Micro.Service.Message.Payment
{
    public class TransactionRejected : Message
    {
        /// <summary>
        /// MerchantCode is represent BuCode or BusinessUnit
        /// example FUN88, TLC, RB88, SPIN8, BETWAY
        /// </summary>
        public string MerchantCode { get; set; }
        public string MemberCode { get; set; }
        public string TransactionId { get; set; }
        public string TransactionType { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime RejectedAt { get; set; }
        public string RejectedBy { get; set; }
        public string Platform { get; set; }
    }
}
