using System.Collections.Generic;
namespace Micro.Service.Message.UnifiedBetDetail
{
    public class KenoBetItem : SubBetItem
    {
        public string DrawNumber { get; set; }
        public string BetChoice { get; set; }
        public decimal? Odds { get; set; }
        public string Result { get; set; }
        public bool Parlay { get; set; }
        public decimal? Commission { get; set; }
        public List<KenoParlayBetItem> KenoParlayBetItemList { get; set; }
    }
}
