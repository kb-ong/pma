using System;

namespace Micro.Service.Message.Payment.P2
{
    public class TransactionApproved : GenericTransactionMessage
    {
        /// <summary>
        ///     Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        ///     Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///     Approved date
        /// </summary>
        public DateTime ApprovedDate { get; set; }

        /// <summary>
        ///     Approved by
        /// </summary>
        public string ApprovedBy { get; set; }
    }
}
