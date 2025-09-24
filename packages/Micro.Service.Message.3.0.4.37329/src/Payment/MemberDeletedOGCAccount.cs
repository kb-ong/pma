namespace Micro.Service.Message.Payment
{
    public class MemberDeletedOGCAccount : Message
    {
        public string MemberCode { get; set; }
        public string OGCBankAccountID { get; set; }
        public string DeletedBy { get; set; }
        public string DeletedAt { get; set; }
    }
}
