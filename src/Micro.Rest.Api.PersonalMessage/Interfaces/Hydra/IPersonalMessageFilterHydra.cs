using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IPersonalMessageFilterHydra
    {
        //int? MessageID { get; set; }
        //int? UsedTemplateID { get; set; }
        int? MessageTypeID { get; set; }
        //int? MessageStatusID { get; set; }
        int? MessageTypeOptionID { get; set; }
        //DateTime? UpdatedDateFrom { get; set; }
        //DateTime? UpdatedDateTo { get; set; }

       
    }
}