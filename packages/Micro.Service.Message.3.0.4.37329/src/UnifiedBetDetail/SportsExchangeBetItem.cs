using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class SportsExchangeBetItem : SubBetItem
    {
        public decimal? Odds { get; set; }
        public decimal? OddsMatched { get; set; }
        public decimal OriginalBetAmount { get; set; }
        public decimal BetAmountRemaining { get; set; }
        public decimal BetAmountLapsed { get; set; }
        public decimal BetAmountCancelled { get; set; }
        public decimal BetAmountVoided { get; set; }
        public decimal BetAmountUnknown { get; set; }
        public string Status { get; set; }
        public string Side { get; set; }
        public DateTime? MatchDate { get; set; }
        public string BetChoice { get; set; }
        public string BetType { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public decimal? CurrencyExchangeRate { get; set; }
        public string MarketId { get; set; }
    }
}
