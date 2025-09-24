using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Common properties 
    ///</Summary>
    public class Base
    {
        ///<Summary>
        /// Creation Date
        ///</Summary>
        public DateTime CreationDate { get; set; }

        ///<Summary>
        /// CreatedBy
        ///</Summary>
        ///
        public string CreatedBy { get; set; }
        ///<Summary>
        /// Updated Date
        ///</Summary>
        ///
        public DateTime? UpdatedDate { get; set; }
        ///<Summary>
        /// Updated By
        ///</Summary>
        ///
        public string UpdatedBy { get; set; }
        ///<Summary>
        /// Page Size
        ///</Summary>
        ///

    }
}