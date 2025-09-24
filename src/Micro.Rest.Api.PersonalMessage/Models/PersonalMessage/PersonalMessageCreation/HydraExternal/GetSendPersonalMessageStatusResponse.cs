using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class GetSendPersonalMessageStatusResponse : ExceptionResponse
    {
        public string TimeStamp { get; set; }
        public List<PersonalMessageStatus> PersonalMessageStatus { get; set; }
    }
}