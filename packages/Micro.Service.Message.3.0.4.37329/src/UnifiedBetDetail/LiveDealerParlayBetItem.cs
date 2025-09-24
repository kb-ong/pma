using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class LiveDealerParlayBetItem
    {
        public long ID { get; set; }
        public long MemberBetDetailID { get; set; }
        public long LiveDealerBetItemID { get; set; }
        public string RoundID { get; set; }
        public string BetChoice { get; set; }
        public string Result { get; set; }
        public string TableID { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
