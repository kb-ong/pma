using System;
using System.Collections.Generic;

namespace Micro.Service.Message.RawBetDetail
{
    public class CMDBetDetail : Event
    {
        public string MemberCode { get; set; }
        public string BetId { get; set; }
        public int SocTransId { get; set; }
        public bool IsFirstHalf { get; set; }
        public DateTime BetDate { get; set; }
        public bool IsHomeGive { get; set; }
        public bool IsBetHome { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Handicap { get; set; }
        public decimal Odds { get; set; }
        public string CurrencyCode { get; set; }
        public decimal WinAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public string WinLoseStatus { get; set; }
        public string BetType { get; set; }
        public string DangerStatus { get; set; }
        public decimal MemberCommission { get; set; }
        public string BetIp { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public int RunHomeScore { get; set; }
        public int RunAwayScore { get; set; }
        public bool IsRunning { get; set; }
        public string RejectReason { get; set; }
        public string SportType { get; set; }
        public int Choice { get; set; }
        public DateTime WorkingDate { get; set; }
        public string OddsType { get; set; }
        public DateTime MatchDate { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public int LeagueId { get; set; }
        public string SpecialId { get; set; }
        public int StatusChange { get; set; }
        public DateTime StatusUpdateTs { get; set; }
        public decimal MemberCommissionSet { get; set; }
        public bool IsCashOut { get; set; }
        public decimal CashOutTotal { get; set; }
        public int Platform { get; set; }
        public decimal CashOutTakeBack { get; set; }
        public decimal CashOutWinLoseAmount { get; set; }
        public string AOSExcluding { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<CMDParlayBetDetail> ParlayList { get; set; }
        public List<CMDCashOutDetail> CashoutList { get; set; }
    }

    public class CMDParlayBetDetail
    {
        public long Id { get; set; }
        public string MemberCode { get; set; }
        public decimal BetAmount { get; set; }
        public int AwayId { get; set; }
        public int AwayScore { get; set; }
        public int Choice { get; set; }
        public DateTime ParlayTicketCreation { get; set; }
        public string CurrencyCode { get; set; }
        public string DangerStatus { get; set; }
        public decimal ExchangeRate { get; set; }
        public string FullTimeScore { get; set; }
        public int HAG { get; set; }
        public decimal Handicap { get; set; }
        public int HomeId { get; set; }
        public int HomeScore { get; set; }
        public string HalfTimeScore { get; set; }
        public bool IsBetHome { get; set; }
        public bool IsFirstHalf { get; set; }
        public bool IsHomeGive { get; set; }
        public bool IsRun { get; set; }
        public int LeagueId { get; set; }
        public string MatchGroupId { get; set; }
        public int MatchId { get; set; }
        public decimal Odds { get; set; }
        public string ParlayDangerStatus { get; set; }
        public decimal ParlayOdds { get; set; }
        public string ParlayStatus { get; set; }
        public string ParlayBetType { get; set; }
        public string BetId { get; set; }
        public decimal RiskLose { get; set; }
        public decimal RiskWin { get; set; }
        public int SocTransId { get; set; }
        public int SocTransParId { get; set; }
        public string SpecialId { get; set; }
        public string SportType { get; set; }
        public string Status { get; set; }
        public DateTime BetDate { get; set; }
        public string BetType { get; set; }
        public DateTime UpdateTS { get; set; }
        public decimal WinAmount { get; set; }
        public decimal WinRate { get; set; }
        public DateTime TransactionDate { get; set; }
        public string AOSExcluding { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    public class CMDCashOutDetail
    {
        public long Id { get; set; }
        public int SocTransId { get; set; }
        public int CashOutTransId { get; set; }
        public string CashOutRefNo { get; set; }
        public decimal CashOutAmount { get; set; }
        public decimal CashOutRiskWin { get; set; }
        public decimal CashOutWinLoseAmount { get; set; }
        public string CashOutDangerStatus { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
