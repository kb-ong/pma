using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Member
{
    public class ActiveStatusUpdate : Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public bool IsActive { get; set; }
    }
}
