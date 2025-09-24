using System.Collections.Generic;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class SportsbookBetItem : SubBetItem
    {
        public long SportsbookLeagueID { get; set; }
        public string SportsbookLeagueName { get; set; }
        public long? MatchID { get; set; }
        public string BetType { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public int SportsbookOddsTypeID { get; set; }
        public decimal? Odds { get; set; }
        public decimal? Handicap { get; set; }
        public string BetChoice { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public bool? RunningBall { get; set; }
        public string Period { get; set; }
        public bool Parlay { get; set; }
        public bool? BAStatus { get; set; } //Currently only Applicable for Oneworks Sportsbook (SP)
        public bool Colossus { get; set; }
        public decimal? JackpotWinAmount { get; set; }
        public List<SportsbookParlayBetItem> SportsbookParlayBetItemList { get; set; }
        public BetTradeBetItem BetTradeBetItem { get; set; }
        public CashOutBetItem CashOutBetItem { get; set; }
        public List<SportsbookColossusBetItem> SportsbookColossusBetItemList { get; set; }
        public bool? IsFreeBet { get; set; } //Currently only Applicable for SB Tech (SBT)
        public decimal? FreeAmount { get; set; } //Currently only Applicable for SB Tech (SBT)
        public decimal? ComboBonusAmount { get; set; } //Currently only Applicable for SB Tech (SBT)
    }
}
