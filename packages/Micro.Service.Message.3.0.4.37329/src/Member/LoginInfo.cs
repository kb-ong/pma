using System;

namespace Micro.Service.Message.Member
{
    public class LoginInfo: Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public string Host { get; set; }
    }
}
