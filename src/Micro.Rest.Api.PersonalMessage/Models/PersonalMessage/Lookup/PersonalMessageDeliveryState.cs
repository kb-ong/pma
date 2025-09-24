using System;

namespace Micro.Rest.Api.PersonalMessage.Models
{


    ///<Summary>
    /// Personal Message Delivery State 
    ///</Summary>
    public class PersonalMessageDeliveryState
    {
        ///<Summary>
        /// Personal Message Delivery State ID
        ///</Summary>
        public int ID { get; set; }
        ///<Summary>
        /// Personal Message Delivery State Name
        ///</Summary>
        public string Name { get; set; }
        ///<Summary>
        /// Creation Date 
        ///</Summary>
        public DateTime CreationDate { get; set; }
        ///<Summary>
        /// Created By
        ///</Summary>
        public string CreatedBy { get; set; }

        ///<Summary>
        /// Personal Message Document Type Active
        ///</Summary>
        public bool? IsActive { get; set; }


    }
}
