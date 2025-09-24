using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface iPersonalMessageFilter
    {
        int? MessageID { get; set; }
        int? UsedTemplateID { get; set; }
        int? MessageTypeID { get; set; }
        int? MessageStatusID { get; set; }
        int? MessageTypeOptionID { get; set; }
        DateTime? UpdatedDateFrom { get; set; }
        DateTime? UpdatedDateTo { get; set; }
        int? PageSize { get; set; }
        int? PageIndex { get; set; }
        List<string> MemberCode { get; set; }
        string Headline { get; set; }

    }
}