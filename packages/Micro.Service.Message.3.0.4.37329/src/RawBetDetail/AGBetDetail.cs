using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class AGBetDetail : Event
    {
        public string BillNo { get; set; }
        public string PlayerName { get; set; }
        public string AgentCode { get; set; }
        public string GameCode { get; set; }
        public decimal NetAmount { get; set; }
        public DateTime BetTime { get; set; }
        public string GameType { get; set; }
        public decimal BetAmount { get; set; }
        public decimal ValidBetAmount { get; set; }
        public int Flag { get; set; }
        public int PlayType { get; set; }
        public string Currency { get; set; }
        public string TableCode { get; set; }
        public string LoginIP { get; set; }
        public DateTime RecalculateTime { get; set; }
        public string PlatformId { get; set; }
        public string PlatformType { get; set; }
        public string Stringex { get; set; }
        public string Remark { get; set; }
        public string Round { get; set; }
        public string Result { get; set; }
        public decimal BeforeCredit { get; set; }
        public int DeviceType { get; set; }
        public int GameCategory { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
