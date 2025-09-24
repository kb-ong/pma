using System;

using System.Collections.Generic;
using Newtonsoft.Json;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message Item for PersonalMessageTransactionResponse
    ///</Summary>
    public class PersonalMessageTransaction : PersonalMessageItem
    {
        public List<IndividualRecipientMessage> IndividualRecipientMessage { get; set; }
        public int TotalRecords { get; set; }

        [JsonIgnore]
        public override string DeliveryStateName { get; set; }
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
        public override string SendTo { get; set; }
        [JsonIgnore]
        public override string CreateBy { get; set; }
        [JsonIgnore]
        public override string UpdatedBy { get; set; }
        [JsonIgnore]
        public override int? UsedTemplateID { get; set; }
        [JsonIgnore]
        public override string PushNotification { get; set; }
        [JsonIgnore]
        public override string Headline{ get; set; }
        [JsonIgnore]
        public override bool IsDefault { get; set; }
        public int? SendToOption { get; set; }
    }
}

