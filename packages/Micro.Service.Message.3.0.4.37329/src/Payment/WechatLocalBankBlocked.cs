namespace Micro.Service.Message.Payment
{
    public class WechatLocalBankBlocked : Message
    {
        public string MemberCode { get; set; }
        public string Action { get; set; }
        public string ActionBy { get; set; }
        public string ActionAt { get; set; }
    }
}
