using System;

namespace Micro.Service.Message.Integration
{

    /// <summary>
    /// The notification of update on bonus applied by Member.
    /// </summary>
    public class MemberBonusUpdateNotification : MemberUpdateNotification
    {

        #region Properties

        /// <summary>
        /// Gets or sets the ID of the bonus applied by Member.
        /// </summary>
        public long PlayerBonusID { get; set; }

        /// <summary>
        /// Gets or sets the type of bonus applied by Member.
        /// </summary>
        public MemberBonusType PlayerBonusType { get; set; }

        /// <summary>
        /// Gets or sets the bonus name applied by Member.
        /// </summary>
        public string BonusName { get; set; }

        /// <summary>
        /// Gets or sets the product applied by Member.
        /// </summary>
        public string Product { get; set; }

        /// <summary>
        /// Gets or sets the giving rate applied by Member.
        /// </summary>
        public decimal? BonusGivingRate { get; set; }

        /// <summary>
        /// Gets or sets the release type.
        /// </summary>
        public int? ReleaseType { get; set; }

        /// <summary>
        /// Gets or sets the release type value.
        /// </summary>
        public decimal? ReleaseTypeValue { get; set; }

        /// <summary>
        /// Gets or sets the amount applied by Member.
        /// </summary>
        public decimal? ApplyAmount { get; set; }

        /// <summary>
        /// Gets or sets the bonus giving applied by Member.
        /// </summary>
        public decimal? BonusGiving { get; set; }

        /// <summary>
        /// Gets or sets the bonus status applied by Member.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        public DateTime? UpdatedDate { get; set; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets the bonus applied date.
        /// </summary>
        public DateTime? BonusAppliedDate { get; set; }

        /// <summary>
        /// Gets or sets the bonsu expired date.
        /// </summary>
        public DateTime? BonusExpiredDate { get; set; }

        public int? BonusRuleID { get; set; }


        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of <see cref="MemberBonusUpdateNotification"/>.
        /// </summary>
        public MemberBonusUpdateNotification()
        {
            PlayerBonusID = 0;
            PlayerBonusType = MemberBonusType.PreBonus;
        }

        #endregion

    }
}
