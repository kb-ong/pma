using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageResponse : ExceptionResponse
    {
        public List<PersonalMessageClass> PersonalMessageList { get; set; }
        public int GrandTotalRecordCount { get; set; }
    }
}