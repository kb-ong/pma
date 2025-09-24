namespace Micro.Service.Message.Payment.P2
{
    public class TransactionCreated : GenericTransactionMessage
    {
        /// <summary>
        ///     Payment group id
        /// </summary>
        public int PaymentGroupId { get; set; }
    }
}
