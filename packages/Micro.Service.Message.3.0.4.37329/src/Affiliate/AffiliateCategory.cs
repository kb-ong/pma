namespace Micro.Service.Message.Affiliate
{
    /// <summary>
    /// The category of the Affiliate.
    /// </summary>
    public class AffiliateCategory
    {

        #region Properties

        /// <summary>
        /// Gets or sets the ID of the <see cref="AffiliateCategory"/>.
        /// </summary>
        public byte ID { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="AffiliateCategory"/>.
        /// </summary>
        public string Name { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of <see cref="AffiliateCategory"/>.
        /// </summary>
        public AffiliateCategory()
        {

        }

        #endregion

    }
}
