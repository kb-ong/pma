using System;

namespace Micro.Service.Message.Payment.P2
{
    public class TransactionRejected : GenericTransactionMessage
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
        ///     Rejected date
        /// </summary>
        public DateTime RejectedDate { get; set; }

        /// <summary>
        ///     Rejected by
        /// </summary>
        public string RejectedBy { get; set; }
    }
}
