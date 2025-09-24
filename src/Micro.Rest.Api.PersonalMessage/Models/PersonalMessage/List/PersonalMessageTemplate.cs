using System;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Runtime.Serialization;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageTemplate : PersonalMessageItem
    {
        public List<PersonalMessageTemplateLang> PersonalMessageTemplateLang { get; set; }
        [JsonProperty(PropertyName = "TemplateID")]
        public override int? MessageID { get; set; }
        [JsonProperty(PropertyName = "TemplateTypeID")]
        public override int? MessageTypeID { get; set; }
        [JsonProperty(PropertyName = "TemplateTypeName ")]
        public override string MessageTypeName { get; set; }
        [JsonProperty(PropertyName = "TemplateTypeOptionName")]
        public override string MessageTypeOptionName { get; set; }
        [JsonProperty(PropertyName = "TemplateTypeOptionID")]
        public override int? MessageTypeOptionID { get; set; }
        [JsonIgnore]
        public override string MessageStatusName { get; set; }
        [JsonIgnore]
        public override string DeliveryStateName { get; set; }
        [JsonIgnore]
        public override int? MessageStatusID { get; set; }
        [JsonIgnore]
        public override int? DeliveryStateID { get; set; }
        [JsonIgnore]
        public override string Title { get; set; }
        [JsonIgnore]
        public override string Content { get; set; }
        [JsonIgnore]
        public override int? LanguageCode { get; set; }
        [JsonIgnore]
        public override DateTime? UpdatedDateFrom { get; set; }
        [JsonIgnore]
        public override DateTime? UpdatedDateTo { get; set; }
        [JsonIgnore]
        public override int? PageSize { get; set; }
        [JsonIgnore]
        public override int? PageIndex { get; set; }
        [JsonIgnore]
        public override List<string> MemberCode { get; set; }
        [JsonIgnore]
        public override string AppTitle { get; set; }
        [JsonIgnore]
        public override bool? ApplyAppLinkURL { get; set; }
        [JsonIgnore]
        public override string AppLinkURL { get; set; }
        [JsonIgnore]
        public override string AppContent { get; set; }
        [JsonIgnore]
        public override bool IsShow { get; set; }
        [JsonIgnore]
        public override bool IsDeleted { get; set; }
        [JsonIgnore]
        public override DateTime? SendOn { get; set; }
        [JsonIgnore]
        public override DateTime? ExpireDate { get; set; }
        [JsonIgnore]
        public override string SendTo { get; set; }
        [JsonIgnore]
        public override int TotalOpenCount { get; set; }
        [JsonIgnore]
        public override int TotalReadCount { get; set; }
        [JsonIgnore]
        public override int? UsedTemplateID { get; set; }
        [JsonIgnore]
        public override bool IsDefault { get; set; }
        [JsonIgnore]
        public override string CreateBy { get; set; }
        [JsonIgnore]
        public override string UpdatedBy { get; set; }
        [JsonIgnore]
        public override string PushNotification { get; set; }


    }
}

