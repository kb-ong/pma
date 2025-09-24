using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class BankInTypeActivate : Message
    {
        public string BankInTypeID { get; set; }
        public string ActivatedBy { get; set; }
        public string ActivatedAt { get; set; }
    }
    public class BankInTypeDeactivate : Message
    {
        public string BankInTypeID { get; set; }
        public string DeactivateBy { get; set; }
        public string DeactivateAt { get; set; }
    }
}
