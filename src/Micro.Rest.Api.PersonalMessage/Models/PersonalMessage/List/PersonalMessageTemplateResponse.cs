
using System.Collections.Generic;


namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageTemplateResponse : ExceptionResponse
    {

        public List<PersonalMessageTemplate> PersonalMessageTemplateList { get; set; }
        public int GrandTotalRecordCount { get; set; }
    }
}