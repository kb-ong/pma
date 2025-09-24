using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class MessageRecipient
    {
        public string MemberCode { get; set; }
        public int MemberLanguage { get; set; }
    }
}