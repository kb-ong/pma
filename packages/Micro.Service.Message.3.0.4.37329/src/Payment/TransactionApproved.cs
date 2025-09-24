using System;

namespace Micro.Service.Message.Payment
{
    public class TransactionApproved : Message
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
        public decimal Amount { get; set; }
        public decimal Charges { get; set; }
        public decimal NetAmount { get; set; }
        public int MethodId { get; set; }
        public string MethodName { get; set; }
        public DateTime ApprovedAt { get; set; }
        public string ApprovedBy { get; set; }
        public string Platform { get; set; }
        public string DepositingWallet { get; set; }
    }
}
