using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class SportsbookColossusBetItem : SubBetItem
    {
        public long SportsbookBetItemID { get; set; }
        public long CbId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string BetType { get; set; }
        public decimal Sold { get; set; }
        public decimal Remains { get; set; }
        public decimal Line { get; set; }
        public string Status { get; set; }
        public decimal WinLossAmount { get; set; }
    }
}
