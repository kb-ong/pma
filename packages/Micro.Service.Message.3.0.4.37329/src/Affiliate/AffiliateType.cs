namespace Micro.Service.Message.Affiliate
{
    /// <summary>
    /// The type of the Affiliate, which indicate the channel that the Affiliate usually used for recruitment.
    /// </summary>
    public class AffiliateType
    {

        #region Properties

        /// <summary>
        /// Gets or sets the ID of the <see cref="AffiliateType"/>.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="AffiliateType"/>.
        /// </summary>
        public string Name { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of <see cref="AffiliateType"/>.
        /// </summary>
        public AffiliateType()
        {

        }

        #endregion

    }
}
