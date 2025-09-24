using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Rewards
{
    public class RewardMembership : Message
    {
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public string Type { get; set; }
        public string MembershipName { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
    }
}
