using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable
{
    public class MessageItem
    {
        public string MemberCode { get; set; }
        public string MessageContent { get; set; }
        public string MessageAppContent { get; set; }
        public int LanguageId { get; set; }

    }
}