using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessageCreationRequest
    {
        [Required]
        public DateTime TimeStamp { get; set; }
        public List<SendPersonalMessage> SendPersonalMessages { get; set; }
    }
}