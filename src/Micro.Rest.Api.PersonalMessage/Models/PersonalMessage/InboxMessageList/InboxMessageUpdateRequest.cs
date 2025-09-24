using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class InboxMessageUpdateRequest
    {
        [Required]
        public string MemberCode { get; set; }
        public List<PersonalMessageUpdateItem> PersonalMessageUpdateItem { get; set; }
        [Required]
        public string ActionBy { get; set; }
        [Required]
        public DateTime Timestamp { get; set; }

    }
}
