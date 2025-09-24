using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageHF : BasePushNotificationMessage
    {
        public int MessageId { get; set; }
        public string MessageTemplateContent { get; set; }
        public List<MessageDetails> MessageDetails { get; set; }
        public PersonalMessageHF ShallowCopy()
        {
            return (PersonalMessageHF)this.MemberwiseClone();
        }
    }

    public abstract class BasePushNotificationMessage
    {
        public int CategoryId { get; set; }

        public bool IsSendToAll { get; set; }

        public string ApplicableSite { get; set; }

        public MessageNotificationType PushNotificationType { get; set; }

        public bool IsSkyNet { get; set; }

        public int? JobID { get; set; }
        public bool IsSportbook { get; set; }
    }

    public class MessageDetails : Details
    {
        public string MessageTitle { get; set; }
        public string MessageContent { get; set; }
        public string AppTitle { get; set; }
        public string AppContent { get; set; }
    }

    public class AnnouncementDetails : Details
    {
        public string AnnouncementTitle { get; set; }
        public string AnnouncementContent { get; set; }
    }

    public abstract class Details
    {
        public string MemberCode { get; set; }

        public int Language { get; set; }

        public string LanguageChar { get; set; }
    }

    public class MessageNotificationType
    {
        public bool IsWeb { get; set; }
        public bool IsNative { get; set; }
    }

    public class MessageObjInbox : PersonalMessageRecord
    {
        public List<string> Inbox_PredefinedMembers { get; set; }
        public string[] Inbox_LangTopic { get; set; }
        public string[] Inbox_LangContent { get; set; }
        public string[] Inbox_LanguageCode { get; set; }
        public string[] Inbox_LangAppTitle { get; set; }
        public string[] Inbox_LangAppContent { get; set; }
    }


    public enum SendToOptionEnum
    {
        All = 1,
        TargetedSegment = 2,
        Individual = 3

    }
}