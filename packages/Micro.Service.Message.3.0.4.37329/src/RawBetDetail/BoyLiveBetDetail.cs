using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class BoyLiveBetDetail: Event
    { 
        public string MemberCode { get; set; }
        public string WagersID { get; set; }
        public DateTime WagersDate { get; set; }
        public string SerialID { get; set; }
        public string RoundNo { get; set; }
        public string GameType { get; set; }
        public string GameCode { get; set; }
        public string Result { get; set; }
        public string Card { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Payoff { get; set; }
        public string Currency { get; set; }
        public string ExchangeRate { get; set; }
        public decimal Commisionable { get; set; }
        public string ResultType { get; set; }
        public string Status { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
