using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Member
{
    public class ProfileUpdate : Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public DateTime? DOB { get; set; }
        public int? Country { get; set; }
        public string Language { get; set; }
    }
}
