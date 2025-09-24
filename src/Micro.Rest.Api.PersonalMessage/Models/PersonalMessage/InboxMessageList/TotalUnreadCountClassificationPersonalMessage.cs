using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// TotalUnreadCountClassification
    ///</Summary>

    public class TotalUnreadCountClassificationPersonalMessage
    {
        ///<Summary>
        /// TotalUnreadPersonalMessage
        ///</Summary>
        public int TotalUnreadPersonalMessage { get; set; }
        ///<Summary>
        /// TotalUnreadDepositWithdrawalCount
        ///</Summary>
        public int TotalUnreadDepositWithdrawalCount { get; set; }
        ///<Summary>
        /// TotalUnreadBonusCount
        ///</Summary>
        public int TotalUnreadBonusCount { get; set; }
    }

}
