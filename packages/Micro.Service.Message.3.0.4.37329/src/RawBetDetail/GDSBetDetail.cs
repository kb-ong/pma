using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class GDSBetDetail: Event
    {
        public string UserId { get; set; }
        public DateTime BetTime { get; set; }
        public long RngId { get; set; }
        public string BetId { get; set; }
        public decimal BetAmount { get; set; }
        public decimal JackpotWin { get; set; }
        public decimal WinLoss { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
