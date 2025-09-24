namespace Micro.Service.Message.Affiliate
{
    /// <summary>
    /// The type of the website that the Affiliate normally used to do marketing.
    /// </summary>
    public class WebsiteType
    {

        #region Properties

        /// <summary>
        /// Gets or sets the ID of the <see cref="WebsiteType"/>.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="WebsiteType"/>.
        /// </summary>
        public string Name { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of <see cref="WebsiteType"/>
        /// </summary>
        public WebsiteType()
        {

        }

        #endregion

    }
}
