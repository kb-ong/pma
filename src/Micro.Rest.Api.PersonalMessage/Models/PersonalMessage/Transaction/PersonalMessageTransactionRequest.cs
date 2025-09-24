
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Micro.Rest.Api.PersonalMessage.Models
{

    ///<Summary>
    /// Personal Message Transaction Request
    ///</Summary>
    public class PersonalMessageTransactionRequest 
    {
        [Required]
        public int PageSize { get; set; }
        [Required]
        public int PageIndex { get; set; }
        [Required(ErrorMessage = "MessageID required.")]
        public int MessageID { get; set; }
        public List<string> MemberCode { get; set; }
        [Required]
        public bool SkipCount { get; set; }
    }
}