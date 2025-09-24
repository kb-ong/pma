using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class RTGBetDetail: Event
    {
        public string MemberCode { get; set; }
        public string PID { get; set; }
        public string FundType { get; set; }
        public long GameNumber { get; set; }
        public DateTime BetTime { get; set; }
        public int GameID { get; set; }
        public int Lines { get; set; }
        public string CurrencyCode { get; set; }
        public string GameName { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Payout { get; set; }
        public decimal BalanceAfterStart { get; set; }
        public decimal BalanceAfterFinish { get; set; }
        public string GameModeDescription { get; set; }
        public int GameModeID { get; set; }
        public int GameReportBehavior { get; set; }
        public long ParentGameNumber { get; set; }
        public bool IsFreeSpin { get; set; }
        public bool IsAutoPlay { get; set; }
        public int Channel { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
