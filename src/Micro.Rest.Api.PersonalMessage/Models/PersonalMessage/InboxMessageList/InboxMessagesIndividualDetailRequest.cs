using System.ComponentModel.DataAnnotations;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class InboxMessagesIndividualDetailRequest
    {
        [Required]
        public string MemberCode { get; set; }
        [Required]
        public int MessageID { get; set; }
        [Required]
        public int LanguageID { get; set; }

    }
}
