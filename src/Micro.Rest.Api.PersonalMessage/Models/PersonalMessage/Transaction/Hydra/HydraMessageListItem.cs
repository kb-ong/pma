using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class HydraMessageListItem : PersonalMessageItemHydra
    {
        [JsonIgnore]
        public override int TotalRecords { get; set; }
        public int No { get; set; }
        public int TotalOpenCount { get; set; }
        public int TotalReadCount { get; set; }
        public int TotalSentRecords { get; set; }
        public string EN_US { get; set; } //1 LanguageID
        public string ZH_CN { get; set; } //2 LanguageID
        public string VI_VN { get; set; } //3 LanguageID
        public string TH_TH { get; set; } //4 LanguageID
        public string ID_ID { get; set; } //5 LanguageID
        public string SendTo { get; set; }
    }
}