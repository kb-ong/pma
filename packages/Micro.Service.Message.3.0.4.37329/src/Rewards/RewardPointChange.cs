using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Rewards
{
    public class RewardPointChange : Message
    {
        public string RecordID { get; set; }
        public string BuCode { get; set; }
        public string MemberCode { get; set; }
        public decimal Points { get; set; }
        public string Remark { get; set; }
        public DateTime UpdateDate { get; set; }
        public string UpdateBy { get; set; }
    }
}
