using System;
using System.Collections.Generic;

namespace Micro.Service.Message.RawBetDetail
{
    public class SPBetDetail : Event
    {
        public long TransactionId { get; set; }
        public long UserId { get; set; }
        public long LeagueId { get; set; }
        public long MatchId { get; set; }
        public int HomeId { get; set; }
        public int AwayId { get; set; }
        public DateTime MatchDate { get; set; }
        public int SportId { get; set; }
        public int BetTypeId { get; set; }
        public long ParlayReferenceId { get; set; }
        public decimal Odds { get; set; }
        public decimal BetAmount { get; set; }
        public DateTime BetDate { get; set; }
        public string Status { get; set; }
        public decimal BuyBackCommission { get; set; }
        public decimal BuyBackAmount { get; set; }
        public decimal WinLossAmount { get; set; }
        public int CurrencyId { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OddsTypeId { get; set; }
        public string BetTeam { get; set; }
        public bool IsLucky { get; set; }
        public string ParlayType { get; set; }
        public string ComboType { get; set; }
        public decimal HomeHandicap { get; set; }
        public decimal AwayHandicap { get; set; }
        public decimal Handicap { get; set; }
        public string BetFrom { get; set; }
        public bool IsLive { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public string ProgramId { get; set; }
        public int RaceNo { get; set; }
        public int RaceLane { get; set; }
        public decimal Commission { get; set; }
        public int LastBallNo { get; set; }
        public int BAStatus { get; set; }
        public long VersionKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public long MarketId { get; set; }
        public string Betchoice { get; set; }
        public List<SPMemberParlayBetItem> ParlayBetItemList { get; set; }
        public List<SPMemberColossusBetItem> ColossusBetItemList { get; set; }
        public List<SPMemberHorseRacingBetItem> HorseRacingBetItemList { get; set; }
    }
    public class SPMemberParlayBetItem
    {
        public long Id { get; set; }
        public long BetDetailId { get; set; }
        public long LeagueId { get; set; }
        public long MatchId { get; set; }
        public int HomeId { get; set; }
        public int AwayId { get; set; }
        public DateTime MatchDate { get; set; }
        public decimal Odds { get; set; }
        public int BetTypeId { get; set; }
        public string BetTeam { get; set; }
        public int SportId { get; set; }
        public decimal HomeHandicap { get; set; }
        public decimal AwayHandicap { get; set; }
        public decimal Handicap { get; set; }
        public bool IsLive { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public string Status { get; set; }
        public DateTime? TransactionDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
    public class SPMemberColossusBetItem
    {
        public long Id { get; set; }
        public long BetDetailId { get; set; }
        public long CbId { get; set; }
        public decimal Sold { get; set; }
        public decimal Remains { get; set; }
        public decimal Line { get; set; }
        public int BetTypeId { get; set; }
        public decimal Stake { get; set; }
        public string Status { get; set; }
        public decimal WinLossAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string BetCheck { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
    public class SPMemberHorseRacingBetItem
    {
        public long Id { get; set; }
        public long BetDetailId { get; set; }
        public decimal Odds { get; set; }
        public int BetTypeId { get; set; }
        public string BetTeam { get; set; }
        public decimal BetAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}

