using System;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class BonusDetails
    {
        public string MemberCode { get; set; }
        public int BonusId { get; set; }
        public string PlayerBonusID { get; set; }
        public DateTime BonusStartDate { get; set; }
        public DateTime? BonusEndDate { get; set; }
        public int? BonusExpireDuration { get; set; }
        public string CouponCode { get; set; }
        public int BonusCategoryID { get; set; }
        public decimal? ReleaseTValue { get; set; }
        public string BonusProgressRatio { get; set; }
        public string BonusProgressValue { get; set; }
        public string Status { get; set; }
        public int LanguageId { get; set; }
        public string BonusTitle { get; set; }
        public bool IsOldBonus { get; set; }

    }
}