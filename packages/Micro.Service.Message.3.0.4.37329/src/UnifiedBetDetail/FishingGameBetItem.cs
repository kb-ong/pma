using System;
namespace Micro.Service.Message.UnifiedBetDetail
{
    public class FishingGameBetItem : SubBetItem
    {
        public string RoundId { get; set; }
        public string Type { get; set; }
        public DateTime? RoundStartTime { get; set; }
        public DateTime? RoundEndTime { get; set; }
        public string RoomId { get; set; }
        public decimal? Cost { get; set; }
        public decimal? Earn { get; set; }
        public int? BetCount { get; set; }
        public decimal? JackpotContribution { get; set; }
        public decimal? JackpotWinAmount { get; set; }
        public bool? FreeSpin { get; set; }
    }
}

