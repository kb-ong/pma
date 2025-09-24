using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class BFRBetDetail: Event
    {
        public long BetId { get; set; }
        public long MemberId { get; set; }
        public string MemberCode { get; set; }
        public decimal ExchangedBetAmount { get; set; }
        public decimal BetAmount { get; set; }
        public decimal Odds { get; set; }
        public bool Side { get; set; }
        public int StatusId { get; set; }
        public decimal? ExchangedWinLossAmount { get; set; }
        public decimal? WinLossAmount { get; set; }
        public decimal Commission { get; set; }
        public string BetfairBetId { get; set; }
        public long CreationDateMilliseconds { get; set; }
        public DateTime CreationDate { get; set; }
        public long? BetDateMilliseconds { get; set; }
        public DateTime BetDate { get; set; }
        public long SelectionId { get; set; }
        public string SelectionName { get; set; }
        public string MarketId { get; set; }
        public string MarketName { get; set; }
        public string EventId { get; set; }
        public string EventName { get; set; }
        public long EventTypeId { get; set; }
        public string EventTypeName { get; set; }
        public long? MatchedDateMilliseconds { get; set; }
        public DateTime? MatchedDate { get; set; }
        public decimal AverageOddsMatched { get; set; }
        public decimal ExchangedBetAmountMatched { get; set; }
        public decimal BetAmountMatched { get; set; }
        public decimal ExchangedBetAmountRemaining { get; set; }
        public decimal BetAmountRemaining { get; set; }
        public decimal ExchangedBetAmountLapsed { get; set; }
        public decimal BetAmountLapsed { get; set; }
        public decimal ExchangedBetAmountCancelled { get; set; }
        public decimal BetAmountCancelled { get; set; }
        public decimal ExchangedBetAmountVoided { get; set; }
        public decimal BetAmountVoided { get; set; }
        public decimal ExchangedBetAmountUnknown { get; set; }
        public decimal BetAmountUnknown { get; set; }
        public string CurrencyCode { get; set; }
        public long? CancelledDateMilliseconds { get; set; }
        public DateTime? CancelledDate { get; set; }
        public long? SettledDateMilliseconds { get; set; }
        public DateTime? SettledDate { get; set; }
        public decimal CurrencyExchangeRate { get; set; }
        public long LastModifiedDateMilliseconds { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

    }
}
