using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Payment
{
    public class MemberBankSettingBatch : Message
    {
        public string MemberCodes { get; set; }
        public string NewCriteriaID { get; set; }
        public string Action { get; set; }
        public string Currency { get; set; }
        public string ActionBy { get; set; }
        public string ActionAt { get; set; }
    }

    public class MemberBankSetting : Message
    {
        public string MemberCode { get; set; }
        public string Action { get; set; }
        public string ActionBy { get; set; }
        public string ActionAt { get; set; }
    }

    public class BankSetting : Message
    {
        public string CriteriaID { get; set; }
        public string Action { get; set; }
        public string ActionBy { get; set; }
        public string ActionAt { get; set; }
    }


}
