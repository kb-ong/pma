namespace Micro.Service.Message.Member
{
    public class E2Message : Message
    {
        public string ApplicationPoint { get; set; }
        public string BlackBoxValue { get; set; }
        public string E2BlackBoxValue { get; set; }
        public string IP { get; set; }
        public string MemberCode { get; set; }
    }
}
