using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models.PersonalMessage
{
    public class MessageCountDetails
    {
        public int MessageId { get; set; }
        public List<string> LanguageList { get; set; }
        public DateTime? ExpiredDate { get; set; }
    }
}