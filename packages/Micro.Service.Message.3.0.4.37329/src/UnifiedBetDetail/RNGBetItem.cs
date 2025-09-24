namespace Micro.Service.Message.UnifiedBetDetail
{
    public class RNGBetItem:SubBetItem
    {
        public string RoundID { get; set; }
        public int BetCount { get; set; }
        public decimal? JackpotContribution { get; set; }
        public decimal? JackpotWinAmount { get; set; }
        public bool FreeSpin { get; set; }
        public string FreeSpinID { get; set; }
        public decimal? FreeSpinValue { get; set; }
        public decimal? FreeSpinCost { get; set; }

    }
}