using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class GetSendPersonalMessageStatusRequest
    {
        [Required]
        public DateTime TimeStamp { get; set; }
        public List<PersonalMessageReq> PersonalMessagesReq { get; set; }
    }
}