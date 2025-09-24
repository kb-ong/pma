using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraHistoryRequest
    {
        public string MemberCode { get; set; }
        public string Language { get; set; }
        public string Title { get; set; }
        public int Type { get; set; }
        public DateTime? UpdatedFrom { get; set; }
        public DateTime? UpdatedTo { get; set; }
    }
}