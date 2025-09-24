namespace Micro.Service.Message.Payment
{
    public class MemberFirstDeposit : Message
    {
        public string MemberCode { get; set; }
        public string DepositID { get; set; }
        public string DepositedAt { get; set; }
    }
}
