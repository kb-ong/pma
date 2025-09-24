using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Rewards
{
    public class RewardMemberLevelUpdate : Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public string NewLevelCode { get; set; }
        public string PreviousLevelCode { get; set; }
        public DateTime UpdateDate { get; set; }
        public string UpdateBy { get; set; }
    }
}
