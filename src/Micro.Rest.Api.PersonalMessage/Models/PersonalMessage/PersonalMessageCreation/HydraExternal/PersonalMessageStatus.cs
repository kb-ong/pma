using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageStatus
    {
        public string SalesforceRefID { get; set; }
        public int PersonalMessageID { get; set; }
        public int PersonalMessageStatusID { get; set; }
    }
}