using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class HydraMessageUpdateItem : PersonalMessageItemHydra
    {

        [JsonIgnore]
        public override string MessageTypeName { get; set; }
        [JsonIgnore]
        public override string MessageTypeOptionName { get; set; }
        [JsonIgnore]
        public override string MessageStatusName { get; set; }
        [JsonIgnore]
        public override string DeliveryStateName { get; set; }
        [JsonIgnore]
        public override int? MessageStatusID { get; set; }
        [JsonIgnore]
        public override int? DeliveryStateID { get; set; }
        [JsonIgnore]
        public override int TotalRecords { get; set; }
        [JsonIgnore]
        public override string DocumentTypeName { get; set; }
        [JsonIgnore]
        public override DateTime? UpdatedDate { get; set; }
        [JsonIgnore]
        public override string CreateBy { get; set; }

    }
}