using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraCreationRequest
    {
        public int MessageID { get; set; }
        public HydraMessageItem MessageItem { get; set; }
        public List<HydraMessageContentLang> MessageContentLang { get; set; }
        public List<string> memberCodes { get; set; }

    }
  
}