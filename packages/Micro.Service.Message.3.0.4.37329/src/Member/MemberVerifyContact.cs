namespace Micro.Service.Message.Member
{
	public class NonMemberEmailMsg
    {
        public string BuCode { get; set; }
        public Currency currency { get; set; }
        public string email { get; set; }
    }
    public class MemberVerifyEmailMsg: NonMemberEmailMsg
    {
        public string memberCode { get; set; }
        
    }
    public class NonMemberMobileMsg
    {
        public string BuCode { get; set; }
        public Currency currency { get; set; }
        public int mobileNumber { get; set; }
    }

    public class MemberVerifyMobileMsg : NonMemberMobileMsg
    {
        public string memberCode { get; set; }

    }
}
