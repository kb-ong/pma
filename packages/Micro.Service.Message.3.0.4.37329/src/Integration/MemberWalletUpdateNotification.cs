namespace Micro.Service.Message.Integration
{

    /// <summary>
    /// The notification of update on Member's wallet.
    /// </summary>
    public class MemberWalletUpdateNotification : MemberUpdateNotification
    {

        #region Properties

        /// <summary>
        /// Gets or sets the ID of the wallet transfer transaction.
        /// </summary>
        public long TransferID { get; set; }

        /// <summary>
        /// Gets or sets the ID of the adjustment transaction that cause the wallet transfer.
        /// </summary>
        /// <remarks>This is normally happen for Deposit and Withdrawal transaction.</remarks>
        public string AdjustmentID { get; set; }

        public string Remark { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize a new instance of <see cref="MemberWalletUpdateNotification"/>.
        /// </summary>
        public MemberWalletUpdateNotification()
        {
            TransferID = 0;
            AdjustmentID = string.Empty;
        }

        #endregion

    }
}
