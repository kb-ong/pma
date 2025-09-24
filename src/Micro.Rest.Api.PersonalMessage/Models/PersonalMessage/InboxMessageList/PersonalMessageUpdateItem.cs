using System.ComponentModel.DataAnnotations;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageUpdateItem
    {
        [Required]
        public int MessageID { get; set; } 
        [Required]
        public int MemberNotificationID { get; set; }
        public bool? IsRead { get; set; }
        public bool? IsOpen { get; set; }
    }
}
