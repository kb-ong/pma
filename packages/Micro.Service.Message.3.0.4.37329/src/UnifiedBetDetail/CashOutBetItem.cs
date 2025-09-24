namespace Micro.Service.Message.UnifiedBetDetail
{
    public class CashOutBetItem : SubBetItem
    {
        public long SportsbookBetItemID { get; set; }
        public decimal CashOutAmount { get; set; }
        public decimal TakeBackAmount { get; set; }
        public decimal CashOutWinLossAmount { get; set; }
        public string CashOutStatus { get; set; }
    }
}
