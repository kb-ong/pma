using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class OTGBetDetail : Event
    {
        public long ProductId { get; set; }
        public string UserName { get; set; }
        public int GameRecordId { get; set; }
        public long OrderNumber { get; set; }
        public int TableId { get; set; }
        public string Stage { get; set; }
        public int Inning { get; set; }
        public int GameNameId { get; set; }
        public int GameBettingKind { get; set; }
        public string GameBettingContent { get; set; }
        public int ResultType { get; set; }
        public decimal BettingAmount { get; set; }
        public decimal CompensateRate { get; set; }
        public decimal WinLossAmount { get; set; }
        public decimal Balance { get; set; }
        public DateTime AddTime { get; set; }
        public int PlatformId { get; set; }
        public long VendorId { get; set; }
        public decimal ValidAmount { get; set; }
        public int GameKind { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
