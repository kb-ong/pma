using System;

namespace Micro.Service.Message.Affiliate
{

    /// <summary>
    /// The details for an Affiliate who help to recruit Member.
    /// </summary>
    public class AffiliateProfile : Message
    {

        #region Properties

        /// <summary>
        /// Gets or sets the Affiliate's code.
        /// </summary>
        public string AffiliateCode { get; set; }

        /// <summary>
        /// Gets or sets the Parent Affiliate's code of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string ParentAffiliateCode { get; set; }

        /// <summary>
        /// Gets or sets the full name of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the currency of the target market of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Gets or sets the preferred language of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the birth date of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public DateTime Birthday { get; set; }

        /// <summary>
        /// Gets or sets the gender of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public bool IsFemale { get; set; }

        /// <summary>
        /// Gets or sets the email of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the country code of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string NationCode { get; set; }

        /// <summary>
        /// Gets or sets the provinces of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// Gets or sets the phone number's International country code prefix of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string ContactPrefix { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the Affiliate's QQ number.
        /// </summary>
        public string QQ { get; set; }

        /// <summary>
        /// Gets or sets the ID of the secret question chosen by the <see cref="AffiliateProfile"/>.
        /// </summary>
        public int SecretQuestionID { get; set; }

        /// <summary>
        /// Gets or sets the answer to the secret question chosen by the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string SecretAnswer { get; set; }

        /// <summary>
        /// Gets or sets the security key of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string SecurityKey { get; set; }

        /// <summary>
        /// Gets or sets the Marketing Manager of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string MarketingManager { get; set; }

        /// <summary>
        /// Gets or sets the Account Manager of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string AccountManager { get; set; }

        /// <summary>
        /// Gets or sets the player's name of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string PlayerAccountName { get; set; }

        /// <summary>
        /// Gets or sets the sub-brand of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string SubBrand { get; set; }

        /// <summary>
        /// Gets or sets the earning model of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public EarningModel EarningsModel { get; set; }

        /// <summary>
        /// Gets or sets the status of the application of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public ApplicationStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the name of the person who approve/reject the Affiliate's application.
        /// </summary>
        public string ApproveRejectBy { get; set; }

        /// <summary>
        /// Gets or sets the date/time when the person approve/reject the Affiliate's application.
        /// </summary>
        public DateTime ApproveRejectAt { get; set; }

        /// <summary>
        /// Gets or sets the reason for approving/rejecting the Affiliate's application.
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the remarks of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the flag that indicate whether the Cost Rebate feature is enabled or not.
        /// </summary>
        public bool EnableCostRebate { get; set; }

        /// <summary>
        /// Gets or sets the flag that indicate whether the Sub-Tracker (Worker) feature is enabled or not.
        /// </summary>
        public bool EnableSubTracker { get; set; }

        /// <summary>
        /// Gets or sets the flag that indicate whether the View Member Contact Details feature is enabled or not.
        /// </summary>
        public bool EnableViewMemberContactDetails { get; set; }

        /// <summary>
        /// Gets or sets the name of the user who create the record.
        /// </summary>
        public string CreateBy { get; set; }

        /// <summary>
        /// Gets or sets the date/time when the record is created.
        /// </summary>
        public DateTime CreateAt { get; set; }

        /// <summary>
        /// Gets or sets the name of the user who last modified the record.
        /// </summary>
        public string UpdateBy { get; set; }

        /// <summary>
        /// Gets or sets the date/time when the record is last modified.
        /// </summary>
        public DateTime UpdateAt { get; set; }

        /// <summary>
        /// Gets or sets last login date
        /// </summary>
        public DateTime LastLogin { get; set; }

        /// <summary>
        /// Gets or sets the category of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public AffiliateCategory Category { get; set; }

        /// <summary>
        /// Gets or sets the type of the <see cref="AffiliateProfile"/>.
        /// </summary>
        public AffiliateType Type { get; set; }

        /// <summary>
        /// Gets or sets the website type that the <see cref="AffiliateProfile"/> used for marketing purpose.
        /// </summary>
        public WebsiteType WebsiteType { get; set; }

        /// <summary>
        /// Gets or Sets the Current Max tier(Earning) which hit by affiliate
        /// </summary>
        public string TierLevel { get; set; }

        /// <summary>
        /// Gets or Sets the flag of first login
        /// </summary>
        public bool IsFirstLogin { get; set; }

        /// <summary>
        /// Gets or Sets the flag to determine show Tutorial or not.
        /// </summary>
        public bool IsShowTutorial { get; set; }

        /// <summary>
        /// Gets or sets the flag that indicate whether the Affiliate is active or not.
        /// </summary>
        public bool IsActive { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of AffiliateProfile.
        /// </summary>
        public AffiliateProfile()
        {

        }

        #endregion

    }
}
