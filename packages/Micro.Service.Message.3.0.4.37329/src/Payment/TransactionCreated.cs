using System;

namespace Micro.Service.Message.Payment
{
    public class TransactionCreated : Message
    {
        /// <summary>
        /// MerchantCode is represent BuCode or BusinessUnit
        /// example FUN88, TLC, RB88, SPIN8, BETWAY
        /// </summary>
        public string MerchantCode { get; set; }
        public string SiteUrl { get; set; }
        public string Language { get; set; }

		//Transaction
		public new string Id { get; set; }
		public string TransactionType { get; set; }
        public string Method { get; set; }
        public DateTime Date { get; set; }
        public string MemberCode { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
        public decimal Charges { get; set; }

        //Bank Account
        public string AccountNumber { get; set; }
        public string AccountHolderName { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }

        //Other
        public bool IsFirstTransaction { get; set; }
        public bool IsRequireKYCVerification { get; set; }
        public bool IsRequireMemberBankAccountVerification { get; set; }
        public string VerificationKey { get; set; }
        public string Platform { get; set; }
    }
}
