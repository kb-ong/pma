using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class GBBetDetail : Event
    {
        public long TicketId { get; set; }
        public string Player { get; set; }
        public string Currency { get; set; }
        public DateTime? BookTime { get; set; }
        public decimal TotalStake { get; set; }
        public DateTime? TicketPayoutTime { get; set; }
        public decimal TotalPayout { get; set; }
        public decimal GlobalJackpot { get; set; }
        public decimal RegionalJackpot { get; set; }
        public decimal ShopJackpot { get; set; }
        public string PaidOutStatus { get; set; }
        public string BettingType { get; set; }
        public string TicketStatus { get; set; }
        public string BetStatus { get; set; }
        public decimal? CombinationCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public GBParlayBetItem ParlayItem { get; set; }
    }
}
