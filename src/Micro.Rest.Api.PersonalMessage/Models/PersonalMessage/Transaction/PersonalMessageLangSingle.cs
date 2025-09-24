using System;

using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// tblPersonalMessageLang data table structure
    ///</Summary>
    public class PersonalMessageLangSingle :  iPersonalMessageLang
    {

        public int? ParentMessageID { get; set; }
        public int? MessageID { get; set; }
        //implements PersonalMessageLang
        public int? LanguageCode { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string AppTitle { get; set; }
        public bool? ApplyAppLinkURL { get; set; }
        public string AppLinkURL { get; set; }
        public string AppContent { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreateBy { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDefault { get; set; }
    }
}
