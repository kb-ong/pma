using System;

namespace Micro.Service.Message.RawBetDetail
{
   public class IPKBetDetail: Event
    {
        public string Nickname { get; set; }
        public string GameCurrencyCode { get; set; }
        public long TransactionId { get; set; }
        public int TableNo { get; set; }
        public int RoomNo { get; set; }
        public long Period { get; set; }
        public string GameCode { get; set; }
        public string TableType { get; set; }
        public DateTime BetDate { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Commission { get; set; }
        public decimal AgentBill { get; set; }
        public decimal WinLossAmount { get; set; }
        public decimal ExchangedWinLossAmount { get; set; }
        public string Card { get; set; }
        public string Hand { get; set; }
        public string Prize { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public decimal ActualBetAmount { get; set; }
        public decimal ExchangedBetAmount { get; set; }
        public string PlayerCurrencyCode { get; set; }
    }
}
