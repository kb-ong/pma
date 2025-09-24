using System.ComponentModel.DataAnnotations;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class MessageContent
    {
        [Required]
        public int LanguageID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string AppTitle { get; set; }
        public string AppContent { get; set; }
        [Required]
        public bool ApplyAppDeepLink { get; set; }
        public string AppDeepLinkURL { get; set; }
    }
}