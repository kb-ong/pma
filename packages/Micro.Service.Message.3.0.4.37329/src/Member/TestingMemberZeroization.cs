using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Member
{
    public class TestingMemberZeroization : Message
    {
        public string BuCode { get; set; }
        public long LogID {get; set;}
        public string ExecutionAt { get; set; }
    }
}
