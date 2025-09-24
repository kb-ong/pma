using System;
using System.Collections.Generic;
using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageFilter: iPersonalMessageFilter
    {
        public int? MessageID { get; set; }
        public int? TemplateID { get; set; }
        public int? MessageTypeID { get; set; }
        public int? TemplateTypeID { get; set; }
        public int? MessageTypeOptionID { get; set; }
        public string MessageTypeOptionIDList { get; set; }
        public int? TemplateTypeOptionID { get; set; }
        public int? MessageStatusID { get; set; }
        public int? DeliveryStateID { get; set; }
        public int? UsedTemplateID { get; set; }

        public DateTime? UpdatedDateFrom { get; set; }
        public DateTime? UpdatedDateTo { get; set; }
        public int? PageSize { get; set; }
        public int? PageIndex { get; set; }
        public List<string> MemberCode { get; set; }
        public string Headline { get; set; }
        public string IndMemberCode { get; set; }
        public int LanguageID { get; set; }
        public int DeliveryStateName { get; set; }
        public string Title { get; set; }
        public string SortBy { get; set; } = "MessageID";
        public bool SortOrder { get; set; } = false;  //0 is Asc false ,1 is Desc true
        public int? LanguageCode { get; set; } //LanguageCode 1=English,2=Chinese,3=Viet,4=Thai,5=Indo (for PMA Listing filter )
        public int? isPredefined { get; set; }//(0=All,1=No,2=Yes) 

    }
}

