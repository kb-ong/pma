using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class KenoParlayBetItem
    {
        public long ID { get; set; }
        public long KenoBetItemID { get; set; }
        public long MemberBetDetailID { get; set; }
        public string DrawNumber { get; set; }
        public string BetChoice { get; set; }
        public int? GameID { get; set; }
        public string Result { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
