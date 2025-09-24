using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class MemberBetDetail : Event
    {
        public long ID { get; set; }
        public string BetID { get; set; }
        public string MemberCode { get; set; }
        public string CurrencyCode { get; set; }
        public string ProviderCode { get; set; }
        public int GameID { get; set; }
        public decimal BetAmount { get; set; }
        public decimal WinLossAmount { get; set; }
        public decimal RakeAmount { get; set; }
        public DateTime BetDate { get; set; }
        public DateTime ResultDate { get; set; }
        public DateTime SettlementDate { get; set; }
        public int BetStatusID { get; set; }
        public int GamePlatformID { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public SubBetItem SubBetItem { get; set; }
        public int ProductGroup { get; set; }
        public string GameCode { get; set; }

    }
}
