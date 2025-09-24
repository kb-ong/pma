using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class GBParlayBetItem
    {
        public long Id { get; set; }
        public long BetDetailID { get; set; }
        public long BetID { get; set; }
        public string BetType { get; set; }
        public string BetResult { get; set; }
        public long EventID { get; set; }
        public decimal? Odd { get; set; }
        public decimal? WinOdd { get; set; }
        public string GameType { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualFinishTime { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
