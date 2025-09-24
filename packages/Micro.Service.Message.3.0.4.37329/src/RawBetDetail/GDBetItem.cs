namespace Micro.Service.Message.RawBetDetail
{
    public class GDBetItem
    {
        public long Id { get; set; }
        public long BetDetailId { get; set; }
        public string GameId { get; set; }
        public string SubBetType { get; set; }
        public string GameResult { get; set; }
        public string WinningBet { get; set; }
        public string TableId { get; set; }
        public string DealerId { get; set; }
    }
}
