namespace Micro.Service.Message.Payment
{
    public class MemberDeletedBanks : Message
    {
        public string MemberCode { get; set; }
        public string BankAccountID { get; set; }
        public string Type { get; set; }
        public string DeletedBy  { get; set; }
        public string DeletedAt  { get; set; }
    }

    public class MemberAddBanks : Message
    {
        public string MemberCode { get; set; }
        public string BankAccountID { get; set; }
        public string Type { get; set; }
        public string AddedBy { get; set; }
        public string AddedAt { get; set; }
    }
}
