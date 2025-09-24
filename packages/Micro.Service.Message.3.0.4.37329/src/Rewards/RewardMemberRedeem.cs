using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Rewards
{
    public class RewardMemberRedeem : Message
    {
        public string BuCode { get; set; }
        public int MemberRedemptionID { get; set; }
        public int RedemptionID { get; set; }
        public string MemberCode { get; set; }
        public string RedemptionName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPoints { get; set; }
        public DateTime SubmitDate { get; set; }
    }
}
