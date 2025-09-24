using System;
using System.Data;
using System.Collections.Generic;
using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class CustomVariableInput
    {
        public int? BonusID { get; set; }
        public int? PromotionID { get; set; }
    }
}
