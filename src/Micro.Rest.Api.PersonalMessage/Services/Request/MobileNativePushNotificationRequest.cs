using Micro.Rest.Api.PersonalMessage.UI.Models.Request;
using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Services.Request
{
    public class MobileNativePushNotificationRequest : ServiceRequestBase
    {
        public MobileNativePushNotificationRequest()
        {
            DeserializeResponse = true;
        }

        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Language { get; set; }
        public string Message { get; set; }
        public string MemberCode { get; set; }
        public int Category { get; set; }
        public List<string> MemberList { get; set; }
        public string Url { get; set; }
        public string Action { get; set; }
        public int BadgeCount { get; set; }
        public int ApplicationType { get; set; }
        public bool IsPMA { get; set; }
    }
}