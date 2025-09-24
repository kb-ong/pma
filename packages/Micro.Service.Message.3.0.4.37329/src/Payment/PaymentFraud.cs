using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class PaymentFraudActivate : Message
    {
        public string PaymentFraudID { get; set; }
        public string ActivatedBy { get; set; }
        public string ActivatedAt { get; set; }
    }

    public class PaymentFraudDeactivate : Message
    {
        public string PaymentFraudID { get; set; }
        public string DeactivatedBy { get; set; }
        public string DeactivatedAt { get; set; }
    }

    public class PaymentFraudAdd : Message
    {
        public string PaymentFraudID { get; set; }
        public string RealName { get; set; }
        public string PhoneNumber { get; set; }
        public string AddedBy { get; set; }
        public string AddedAt { get; set; }
    }

    public class PaymentFraudUpdate : Message
    {
        public string PaymentFraudID { get; set; }
        public string RealName { get; set; }
        public string PhoneNumber { get; set; }
        public string IdentityNumber { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedAt { get; set; }
    }
}
