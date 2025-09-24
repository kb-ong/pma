using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageCreationRequest
    {
        [Required]
        public int TemplateID { get; set; }
        [Required]
        public List<string> MemberCode { get; set; }
        [Required]
        public bool IsSendToAll { get; set; }
        [Required]
        public DateTime SendOn { get; set; }
        public DateTime? ExpireOn { get; set; }
        public CustomVariableInput CustomVariableInput { get; set; }


    }
}
