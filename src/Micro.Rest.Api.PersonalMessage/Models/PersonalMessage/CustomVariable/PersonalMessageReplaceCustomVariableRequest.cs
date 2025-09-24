using System;
using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageReplaceCustomVariableRequest
    {
        public List<string> MemberCode { get; set; }
        public int TemplateID { get; set; }
        public int? BonusID { get; set; }
        public int? PromotionID { get; set; }

    }
}
