using System;

namespace Micro.Service.Message
{
	public class MemberQueryTicket
    {
        public string UniqueKey { get; set; }
        public BusinessUnit BusinessUnit { get; set; }
        public string MemberCode { get; set; }
        public DateTime createdDatetime { get; set; }
    }
}
