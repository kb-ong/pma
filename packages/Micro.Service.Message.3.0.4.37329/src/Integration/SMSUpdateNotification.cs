using System;

namespace Micro.Service.Message.Integration
{
    public class SMSUpdateNotification
    {
        public int RecordID { get; set; }
        public string MemberCode { get; set; }
        public string Currency { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public string EventType { get; set; }
        public string Id { get; set; }
        public DateTime DateTimeCreated { get; set; }
    }
}
