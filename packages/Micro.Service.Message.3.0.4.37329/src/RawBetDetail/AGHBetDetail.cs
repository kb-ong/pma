using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class AGHBetDetail : Event
    {
        public string TradeNo { get; set; }
		public new string ReferenceId { get; set; }
		public string PlayerName { get; set; }
        public string SceneId { get; set; }
        public string PlatformType { get; set; }
        public string AgentCode { get; set; }
        public DateTime SceneStartTime { get; set; }
        public string RoomId { get; set; }
        public string Roombet { get; set; }
        public decimal Earn { get; set; }
        public decimal JackpotContribution { get; set; }
        public decimal JackpotWinAmount { get; set; }
        public decimal PreviousAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal WinLossAmount { get; set; }
        public string GameCode { get; set; }
        public DateTime BetTime { get; set; }
        public decimal BetAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Currency { get; set; }
        public string LoginIP { get; set; }
        public string Remark { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
