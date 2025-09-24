using System;

namespace Micro.Service.Message.Payment.P2
{
    public class GenericTransactionMessage : Message
    {
        /// <summary>
        ///     Brand or Business unit e.g. FUN88
        /// </summary>
        public string MerchantCode { get; set; }

        /// <summary>
        ///     Site url e.g. www.fun88.com
        /// </summary>
        public string SiteUrl { get; set; }

        /// <summary>
        ///     Language code
        /// </summary>
        public string LanguageCode { get; set; }

        /// <summary>
        ///     Transaction id
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///     Transaction type
        ///     "Deposit" or "Withdrawal"
        /// </summary>
        public string TransactionType { get; set; }

        /// <summary>
        ///     Member code
        /// </summary>
        public string MemberCode { get; set; }

        /// <summary>
        ///     Currency code
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        ///     Transaction amount
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        ///     Charges
        /// </summary>
        public decimal Charges { get; set; }

        /// <summary>
        ///     Transaction date
        /// </summary>
        public DateTime TransactionDate { get; set; }
    }
}
