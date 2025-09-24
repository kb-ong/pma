using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class SAGBetDetail : Event
    {
        public string MemberCode { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime BetDate { get; set; }
        public int TableId { get; set; }
        public string Detail { get; set; }
        public long GameId { get; set; }
        public int Round { get; set; }
        public int Set { get; set; }
        public long BetId { get; set; }
        public string GameType { get; set; }
        public int BetType { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Payout { get; set; }
        public bool Success { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
