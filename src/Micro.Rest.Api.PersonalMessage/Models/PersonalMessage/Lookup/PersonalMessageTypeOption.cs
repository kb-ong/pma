using System;

namespace Micro.Rest.Api.PersonalMessage.Models
{


    ///<Summary>
    /// Personal Message Type Option
    ///</Summary>
    public class PersonalMessageTypeOption
    {
        ///<Summary>
        /// Personal Message Type Option ID
        ///</Summary>
        public int ID { get; set; }
        ///<Summary>
        /// Personal Message Type Option Name
        ///</Summary>
        public string Name { get; set; }
        ///<Summary>
        /// Personal Message Type Option IsActive
        ///</Summary>
        public bool? IsActive { get; set; }


    }
}
