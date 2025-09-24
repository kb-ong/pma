using System.Collections.Generic;


namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message Type Option
    ///</Summary>
    public class PersonalMessageTypeOptionResponse : ExceptionResponse
    {
        public List<PersonalMessageTypeOption> PersonalMessageTypeOptions { get; set; }
    }
}
