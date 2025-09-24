using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class SPGBetDetail: Event
    { 
        public string TicketId { get; set; }
        public string AccountId { get; set; }
        public DateTime BetDate { get; set; }
        public string CategoryId { get; set; }
        public string GameCode { get; set; }
        public string Currency { get; set; }
        public decimal BetAmount { get; set; }
        public string Result { get; set; }
        public decimal WinLoss { get; set; }
        public decimal JackpotAmount { get; set; }
        public string BetIp { get; set; }
        public long LuckyDrawId { get; set; }
        public bool Completed { get; set; }
        public int RoundId { get; set; }
        public int Sequence { get; set; }
        public string Channel { get; set; }
        public decimal Balance { get; set; }
        public decimal JPWin { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
