namespace Micro.Service.Message.Affiliate
{
    /// <summary>
    /// The enum of the application status of the Affiliate.
    /// </summary>
    public enum ApplicationStatus : byte
    {
        /// <summary>
        /// The Affiliate's application is pending for approval.
        /// </summary>
        Pending = 0,
        /// <summary>
        /// The Affiliate's application is approved.
        /// </summary>
        Approved,
        /// <summary>
        /// The Affiliate's application is rejected.
        /// </summary>
        Rejected
    }
}
