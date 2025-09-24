using System;

namespace Micro.Service.Message.Member
{
    public class MemberRegistration: Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public string AffiliateCode { get; set; }
        public string Currency { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Language { get; set; }
        public int? Gender { get; set; }
        public DateTime? DOB { get; set; }
        public int? Country { get; set; }
        public int RegistrationSite { get; set; }
        public string IpAddress { get; set; }
        public string Pixel { get; set; }
    }
}
