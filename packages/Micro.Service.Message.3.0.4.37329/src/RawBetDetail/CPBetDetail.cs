using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class CPBetDetail : Event
    {
        public string TransactionId { get; set; }
        public string MemberId { get; set; }
        public string Currency { get; set; }
        public decimal BalanceStart { get; set; }
        public decimal BalanceEnd { get; set; }
        public int IsRevocation { get; set; }
        public int GameType { get; set; }
        public int TableId { get; set; }
        public string ShoeId { get; set; }
        public string PlayId { get; set; }
        public decimal BetPoints { get; set; }
        public string BetPointDetail { get; set; }
        public string BetResult { get; set; }
        public string BetResultDetail { get; set; }
        public decimal WinOrLoss { get; set; }
        public string BetIP { get; set; }
        public decimal AvailableBet { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
