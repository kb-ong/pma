using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class MessageVariable
    {
        public int MessageVariableId { get; set; }
        public string Area { get; set; }
        public string Property { get; set; }
        public int MessageVariableTypeID { get; set; }
        public string VariableValue { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string DefaultCustomVariable { get; set; }
        public string WithFallbackCustomVariable { get; set; }

    }
}