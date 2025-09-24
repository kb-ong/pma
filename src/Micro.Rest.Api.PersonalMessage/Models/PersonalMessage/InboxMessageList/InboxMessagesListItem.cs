using System;
using Newtonsoft.Json;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class InboxMessagesListItem : PMHydraMessageContentLang
    {
        public int? MemberNotificationID { get; set; }
        public int? MessageID { get; set; }
        public int? LanguageCode { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public virtual string AppTitle { get; set; }
        public virtual bool? ApplyAppLinkURL { get; set; }
        public virtual string AppLinkURL { get; set; }
        public virtual string AppContent { get; set; }
        public int? MessageTypeID { get; set; }
        public string MessageTypeName { get; set; }
        public int? MessageTypeOptionID { get; set; }
        public string MessageTypeOptionName { get; set; }
        public virtual int? MessageStatusID { get; set; }
        public virtual string MessageStatusName { get; set; }
        public DateTime? SendOn { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsOpen { get; set; }
        public bool IsRead { get; set; }
        public int SendToOption { get; set; }
        [JsonIgnore]
        public virtual int? UsedTemplateID { get; set; }
        public int? MemberNotificationCategoryID { get; set; }
        public ActionPersonalMessage Action { get; set; }
        [JsonIgnore]
        public int LanguageId { get; set; }
    }
}
