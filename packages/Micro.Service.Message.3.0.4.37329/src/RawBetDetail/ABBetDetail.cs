using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class ABBetDetail : Event
    {
        public long BetNum { get; set; }
        public string Client { get; set; }
        public string GameRoundId { get; set; }
        public int GameType { get; set; }
        public DateTime  BetDate { get; set; }
        public decimal BetAmount { get; set; }
        public decimal ValidBetAmount { get; set; }
        public decimal WinLossAmount { get; set; }
        public int State { get; set; }
        public int BetStatus { get; set; }
        public string CurrencyCode { get; set; }
        public int BetTypeId { get; set; }
        public string GameResult { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime GameRoundEndTime { get; set; }
        public DateTime GameRoundStartTime { get; set; }
        public string TableName { get; set; }
        public int Commission { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
