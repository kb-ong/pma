namespace Micro.Service.Message.Payment
{
    public class PaymentBlacklisted : Message
    {
        public string MemberCode { get; set; }
        public string TransactionID { get; set; }
        public string TransactionType { get; set; }
        public string BlacklistedAt { get; set; }
        public string BlacklistedBy { get; set; }
    }
    public class PaymentWhitelisted : Message
    {
        public string MemberCode { get; set; }
        public string TransactionID { get; set; }
        public string TransactionType { get; set; }
        public string WhitelistedAt { get; set; }
        public string WhitelistedBy { get; set; }
    }

    public class PaymentBlacklistBatch : Message
    {
        public string MemberCodes { get; set; }
        public string TransactionType { get; set; }
        public string BlacklistedAt { get; set; }
        public string BlacklistedBy { get; set; }
    }
}
