namespace Micro.Service.Message.UnifiedBetDetail
{
    public class BetTradeBetItem : SubBetItem
    {
        public long SportsbookBetItemID { get; set; }
        public decimal BuyBackAmount { get; set; }
        public string Status { get; set; }
        public decimal Commission { get; set; }
    }
}
