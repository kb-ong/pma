namespace Micro.Service.Message.Payment
{
    public class TransactionCheckList : Message
    {
        public string MemberCode { get; set; }
        public string TransactionID { get; set; }
        public string TransactionType { get; set; }
        public string ProcessCode { get; set; }
        public string Action { get; set; }
        public string ActionBy { get; set; }
        public string ActionAt { get; set; }
    }
}
