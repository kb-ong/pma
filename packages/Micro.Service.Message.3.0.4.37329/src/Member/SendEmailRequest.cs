using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Member
{
    public class SendEmailRequest : Message
    {
        public string BuCode { get; set; }
        public int EmailType { get; set; }
        public string MemberCode { get; set; }
        public string Language { get; set; }
        public string Param { get; set; }
        public string Email { get; set; }
        public string OptionalTemplateInfo { get; set; }
    }
}
