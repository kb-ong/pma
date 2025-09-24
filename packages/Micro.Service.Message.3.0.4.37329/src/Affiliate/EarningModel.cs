namespace Micro.Service.Message.Affiliate
{
    /// <summary>
    /// The enum for the earning model supported by the system.
    /// </summary>
    public enum EarningModel : int
    {
        /// <summary>
        /// Tier-based earning model.
        /// </summary>
        LM = 1,
        /// <summary>
        /// Fixed rate earning model that focus on building the downline.
        /// </summary>
        /// <remarks>Also known as Agent Model.</remarks>
        CM = 3
    }

}
