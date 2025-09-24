using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class PaymentRiskUpdate : Message
    {
        public string MemberCodes { get; set; }
        public string NewPaymentRiskID { get; set; }
        public string Remark { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedAt { get; set; }
    }
}
