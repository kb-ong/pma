using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class InboxMessagesDetail : InboxMessagesListItem
    {
        [JsonIgnore]
        public override bool? ApplyAppLinkURL { get; set; }
        [JsonIgnore]
        public override string AppLinkURL { get; set; }
        [JsonIgnore]
        public override int? UsedTemplateID { get; set; }

    }
}
