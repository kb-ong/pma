using System.Collections.Generic;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class LiveDealerBetItem : SubBetItem
    {
        public string RoundID { get; set; }
        public int BetCount { get; set; }

        public string BetChoice { get; set; }

        public string Result { get; set; }
        public string TableID { get; set; }

        #region Only for CP 
        public string ShoeID { get; set; }
        public string ShoeRoundID { get; set; }
        #endregion

        public bool Parlay { get; set; }

        public decimal? JackpotContribution { get; set; }
        public decimal? JackpotWinAmount { get; set; }

        public List<LiveDealerParlayBetItem> LiveDealerParlayBetItemList { get; set; }
    }
}