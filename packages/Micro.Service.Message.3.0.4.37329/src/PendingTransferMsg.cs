using System;

namespace Micro.Service.Message
{
    public class PendingTransferMsg
    {
        public string TransferId { get; set; }
        public string MemberCode { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
