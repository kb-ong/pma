using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class PTBetDetail: Event
    {
        public string UserName { get; set; }
        public string MemberCode { get; set; }
        public string Currency { get; set; }
        public int WindowId { get; set; }
        public int GameId { get; set; }
        public long GameCode { get; set; }
        public string GameType { get; set; }
        public string GameName { get; set; }
        public string GameNameCode { get; set; }
        public long SessionId { get; set; }
        public decimal BetAmount { get; set; }
        public decimal WinAmount { get; set; }
        public decimal ProgressiveBetAmount { get; set; }
        public decimal ProgressiveWinAmount { get; set; }
        public decimal Balance { get; set; }
        public decimal CurrentBet { get; set; }
        public DateTime GameDate { get; set; }
        public string LiveNetwork { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
