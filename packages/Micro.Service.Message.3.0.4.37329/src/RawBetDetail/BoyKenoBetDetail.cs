using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class BoyKenoBetDetail: Event
    {
        public string MemberCode { get; set; }
        public string WagersID { get; set; }
        public DateTime WagersDate { get; set; }
        public string GameType { get; set; }
        public string Result { get; set; }
        public decimal BetAmount { get; set; }
        public decimal PayOff { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Commission { get; set; }
        public string IsPaid { get; set; }
        public string Origin { get; set; }
        public DateTime ModifiedDate { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
