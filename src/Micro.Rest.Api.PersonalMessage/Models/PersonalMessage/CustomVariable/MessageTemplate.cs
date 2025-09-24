using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class MessageTemplate
    {
        public string Content { get; set; }
        public string AppContent { get; set; }
        public int LanguageId { get; set; }
        public bool IsDefault { get; set; }
    }
}