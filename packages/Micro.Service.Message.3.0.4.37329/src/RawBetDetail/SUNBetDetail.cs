using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class SUNBetDetail : Event
    {
        public string UgsBetId { get; set; }
        public string TxId { get; set; }
        public string BetId { get; set; }
        public DateTime BetOn { get; set; }
        public DateTime BetClosedOn { get; set; }
        public DateTime BetUpdatedOn { get; set; }
        public DateTime TimeStamp { get; set; }
        public string RoundId { get; set; }
        public string RoundStatus { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal RiskAmt { get; set; }
        public decimal WinAmt { get; set; }
        public decimal WinLoss { get; set; }
        public decimal BeforeBal { get; set; }
        public decimal PostBal { get; set; }
        public string Cur { get; set; }
        public string GameProvider { get; set; }
        public string GameName { get; set; }
        public string GameId { get; set; }
        public string PlatformType { get; set; }
        public string IpAddress { get; set; }
        public string BetType { get; set; }
        public string PlayType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
