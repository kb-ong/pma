using System;
using System.Collections.Generic;

namespace Micro.Service.Message.PseudoWallet
{
    public class PSWCreation : Message
    {
        public string MemberCode { get; set; }

        public List<PSWEntity> Entities { get; set; }
    }

    public class PSWEntity
    {
        public PSWType Type { get; set; }
        
        public decimal Buy { get; set; }

        public decimal Get { get; set; }

        public string RefID { get; set; }

        public decimal Turnover { get; set; }

        public decimal Post { get; set; }

        public decimal PrematureAmount { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ExpiredDate { get; set; }

        public int Order { get; set; }
    }
}
