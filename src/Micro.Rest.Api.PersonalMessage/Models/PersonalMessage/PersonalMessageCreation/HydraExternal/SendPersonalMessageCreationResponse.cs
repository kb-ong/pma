using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessageCreationResponse : ExceptionResponse
    {
        public string TimeStamp { get; set; }
        public List<SendPersonalMessagesRes> SendPersonalMessagesRes { get; set; }
    }
}