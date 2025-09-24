using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class LBKBetDetail : Event
    {
        public string MemberCode { get; set; }
        public string MemberType { get; set; }
        public string SessionToken { get; set; }
        public long BetId { get; set; }
        public string BetNumber { get; set; }
        public long MatchNumber { get; set; }
        public string MatchArea { get; set; }
        public long MatchId { get; set; }
        public string BetType { get; set; }
        public string BetContent { get; set; }
        public string CurrencyCode { get; set; }
        public decimal BetAmount { get; set; }
        public decimal BetOdds { get; set; }
        public decimal BetWinning { get; set; }
        public string BetResult { get; set; }
        public string BetStatus { get; set; }
        public DateTime BetTime { get; set; }
        public DateTime TransactionTime { get; set; }
        public string Platform { get; set; }
        public string PreviousBetId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
