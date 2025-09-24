using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{

    public class HydraMessageContentLang : IPersonalMessageLangHydra
    {
        public int MessageContentLangId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int LanguageCode { get; set; }
        public string AppTitle { get; set; }
        public bool? ApplyAppLinkURL { get; set; }
        public string AppLinkURL { get; set ; }
        public string AppContent { get ; set ; }
        public string CreateBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}