using System;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// tblPersonalMessage data table structure
    ///</Summary>
    public class PersonalMessageSingle : PersonalMessageItem
    {
        
        public int? DocTypeID { get; set; }
        public string CreateBy { get; set; }
        public string UpdatedBy { get; set; }
        [JsonIgnore]
        public override string MessageTypeName { get; set; }
        [JsonIgnore]
        public override string MessageTypeOptionName { get; set; }
        [JsonIgnore]
        public override string MessageStatusName { get; set; }
        [JsonIgnore]
        public override string DeliveryStateName { get; set; }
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
        public override int TotalOpenCount { get; set; }
        [JsonIgnore]
        public override int TotalReadCount { get; set; }
        [JsonIgnore]
        public override bool IsDefault { get; set; }

    }
}
