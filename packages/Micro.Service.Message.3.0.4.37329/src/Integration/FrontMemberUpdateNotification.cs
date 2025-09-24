using System;

namespace Micro.Service.Message.Integration
{
    public class FrontMemberUpdateNotification : MemberUpdateNotification
    {
        public FrontMemberUpdateNotification()
        {

        }

        public int RecordId { get; set; }

    }
}
