using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraUpdateRequest
    {
        public HydraMessageUpdateItem MessageItem { get; set; }
        public List<HydraMessageUpdateContentLang> MessageContentLang { get; set; }
        public List<string> memberCodes { get; set; }
        public bool EditMessageJobFlag { get; set; }
        public bool EditExpiryMessageJobFlag { get; set; }
    }
  
}