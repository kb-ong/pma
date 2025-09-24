using System;

namespace Micro.Rest.Api.PersonalMessage.Models
{

    ///<Summary>
    /// Personal Message Document Type
    ///</Summary>
    public class PersonalMessageDocumentType : Base
    {
        ///<Summary>
        /// Personal Message Document Type ID
        ///</Summary>
        public int ID { get; set; }
        ///<Summary>
        /// Personal Message Document Type Name
        ///</Summary>
        public string Name { get; set; }

        ///<Summary>
        /// Personal Message Document Type Active
        ///</Summary>
        public bool? IsActive { get; set; }


    }
}
