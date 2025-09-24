using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models.Member
{
    public class MemberLanguageCountRequest
    {
        public IEnumerable<string> LanguageList { get; set; }
        public DateTime? DateRegisteredTo { get; set; }
    }
}