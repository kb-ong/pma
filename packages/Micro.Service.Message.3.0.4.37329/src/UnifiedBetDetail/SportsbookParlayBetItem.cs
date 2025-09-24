using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class SportsbookParlayBetItem
    {
        public long ID { get; set; }
        public long SportsbookBetItemID { get; set; }
        public long MemberBetDetailID { get; set; }
        public long SportsbookLeagueID { get; set; }
        public string SportsbookLeagueName { get; set; }
        public int GameID { get; set; }
        public long? MatchID { get; set; }
        public DateTime? MatchDate { get; set; }
        public string BetType { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public decimal? Odds { get; set; }
        public decimal? Handicap { get; set; }
        public string BetChoice { get; set; }
        public bool? RunningBall { get; set; }
        public string Period { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string MarketID { get; set; }
    }
}
