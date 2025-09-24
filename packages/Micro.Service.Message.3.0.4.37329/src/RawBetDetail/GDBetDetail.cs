using System;
using System.Collections.Generic;

namespace Micro.Service.Message.RawBetDetail
{
    public class GDBetDetail : Event
    {
        public string UserId { get; set; }
        public DateTime BetTime { get; set; }
        public DateTime BalanceTime { get; set; }
        public string ProductId { get; set; }
        public string GameInterface { get; set; }
        public string BetId { get; set; }
        public string BetType { get; set; }
        public decimal BetAmount { get; set; }
        public decimal WinLoss { get; set; }
        public string BetResult { get; set; }
        public string BetArrays { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<GDBetItem> BetItemList { get; set; }
    }
}
