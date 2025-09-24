using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class MemberStatisticsRequest
    {
        [Required]
        public string MemberCode { get; set; }
        [Required]
        public string Culture { get; set; }
        [Required]
        public string Platform { get; set; }

    }
}
