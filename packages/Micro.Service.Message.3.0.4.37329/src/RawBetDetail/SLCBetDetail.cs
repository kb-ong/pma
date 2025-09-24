using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class SLCBetDetail : Event
    {
        public int FetchId { get; set; }
        public string PlayerId { get; set; }
        public int BetId { get; set; }
        public DateTime BetDate { get; set; }
        public decimal BetAmount { get; set; }
        public DateTime ResultDate { get; set; }
        public decimal WinLossAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionBaseAmount { get; set; }
        public string BetDetail { get; set; }
        public string CurrencyCode { get; set; }
        public int TableId { get; set; }
        public string GameStatus { get; set; }
        public string WinLossStatus { get; set; }
        public string SettledStatus { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

    }
}
