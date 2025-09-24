using System;
using System.Net;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageLang : iPersonalMessageLang
    {
        [JsonIgnore]
        public int? ParentMessageID { get; set; }
        [JsonIgnore]
        public int? MessageID { get; set; }
        //implements PersonalMessageLang

        
        public int? LanguageCode { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        public string AppTitle { get; set; }
        public bool? ApplyAppLinkURL { get; set; }
        public string AppLinkURL { get; set; }
        public string AppContent { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        [JsonIgnore]
        public bool IsDefault { get; set; }
        [JsonIgnore]
        public string CreateBy { get; set; }
        [JsonIgnore]
        public string UpdatedBy { get; set; }

        public PersonalMessageLang() { }

        public PersonalMessageLang(HydraMessageContentLang contentLang) 
        {
            LanguageCode = StringHelper.GetInt(contentLang.LanguageCode);
            Title = WebUtility.UrlEncode(StringHelper.GetString(contentLang.Title));
            Content = WebUtility.UrlEncode(StringHelper.GetString(contentLang.Content));
            AppTitle = WebUtility.UrlEncode(StringHelper.GetString(contentLang.AppTitle));
            ApplyAppLinkURL = StringHelper.GetBoolean(contentLang.ApplyAppLinkURL);
            AppLinkURL = StringHelper.GetString(contentLang.AppLinkURL);
            AppContent = WebUtility.UrlEncode(StringHelper.GetString(contentLang.AppContent));
            IsDefault = false;
        }

    }
}
