namespace Micro.Service.Message.Payment.P2
{
    public class WithdrawalPaymentChecklistFailed : Message
    {
        /// <summary>
        ///     Brand or Business unit e.g. FUN88
        /// </summary>
        public string MerchantCode { get; set; }

        /// <summary>
        ///     Transaction id
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///     Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        ///     Process priority
        ///     Lower value represents higher priority
        /// </summary>
        public int ProcessPriority { get; set; }
    }
}
