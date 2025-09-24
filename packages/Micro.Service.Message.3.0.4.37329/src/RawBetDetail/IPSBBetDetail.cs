using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class IPSBBetDetail : Event
    {
        public long BetId { get; set; }
        public DateTime BetDate { get; set; }
        public string MemberCode { get; set; }
        public DateTime MatchDateTime { get; set; }
        public string SportsName { get; set; }
        public long MatchID { get; set; }
        public string LeagueName { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public string FavouriteTeamFlag { get; set; }
        public string BetType { get; set; }
        public string Selection { get; set; }
        public decimal Handicap { get; set; }
        public string OddsType { get; set; }
        public decimal Odds { get; set; }
        public decimal BetAmount { get; set; }
        public decimal WinLossAmount { get; set; }
        public int HtHomeScore { get; set; }
        public int HtAwayScore { get; set; }
        public int FtHomeScore { get; set; }
        public int FtAwayScore { get; set; }
        public int BetHomeScore { get; set; }
        public int BetAwayScore { get; set; }
        public decimal BtBuyBack { get; set; }
        public string BtStatus { get; set; }
        public decimal BtComission { get; set; }
        public decimal ActualStake { get; set; }
        public string BettingMethod { get; set; }
        public int SportId { get; set; }
        public int LeagueId { get; set; }
        public bool Settled { get; set; }
        public bool BetCancelled { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
