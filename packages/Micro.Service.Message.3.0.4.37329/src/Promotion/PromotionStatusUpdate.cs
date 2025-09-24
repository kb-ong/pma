using System;
using System.Collections.Generic;

namespace Micro.Service.Message.Promotion
{
    public class PromotionStatusUpdate: Message
    {
        public string Bucode { get; set; }
        public string MemberCode { get; set; }
        public List<UiCultureName> UiCultureNames { get; set; }
        public long MemberPromotionUnitId { get; set; }
        /// <summary>
        ///Pending = 1,
        ///Serving = 2,
        ///Released = 3,
        ///Served = 4,
        ///PendingCancel = 5,
        ///Cancelled = 6,
        ///Expired = 7,
        ///PendingExpire = 8,
        ///PendingServing = 9,
        ///PendingServed = 10,
        ///PendingPullBack = 11,
        ///Rejected = 12
        /// </summary>
        public int PromotionStatusId { get; set; }
        public string ReleaseWallet { get; set; }
        public int PromotionTypeId { get; set; }
        public decimal ApplyAmount { get; set; }
        public decimal GivenAmount { get; set; }
        public string ReferenceId { get; set; }
        public DateTime? AppliedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ReleasedDate { get; set; }
        public DateTime? ClaimExpiryDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string CurrencyCode { get; set; }
        public int PaymentModeId { get; set; }
        public int PromotionTypeCategoryId { get; set; }
        public bool IsMemberPreferredWallet { get; set; }
        public long CampaignPromotionExecutionId { get; set; }
    }

    public class UiCultureName
    {
        public bool IsDefault { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
    }
}