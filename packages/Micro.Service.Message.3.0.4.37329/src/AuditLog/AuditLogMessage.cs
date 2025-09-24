using System;

namespace Micro.Service.Message.AuditLog
{
    public class ActivityLogMessage : Message
    {
        public string BuCode { get; set; }
        public int ModuleReferenceId { get; set; }
        public int Action { get; set; }
        public string ReferenceId { get; set; }
        public string Remarks { get; set; }
        public string RequestedBy { get; set; }
        public DateTime RequestedDateTime { get; set; }
        public Byte RequesterType { get; set; } // 0 = BO User; 1 = Member
        public bool IsMemberActivity { get; set; } // If Audit Log visible at Member Activity Stream Function
        public bool IsBackendActivity { get; set; } // If Audit Log visible at Backoffice Audit Log Function
        public bool IsCompletion { get; set; } // Only applicable if IsMemberActivity True
        public bool IsStatusChanged { get; set; } // Only applicable if IsMemberActivity True
        public string MemberCode { get; set; }
    }

    public class DataAuditLogMessage : ActivityLogMessage
    {
        public string BeforeValue { get; set; }
        public string AfterValue { get; set; }
    }
}
