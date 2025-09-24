using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageReplaceCustomVariableResponse : ExceptionResponse
    {
        public List<PersonalMessageMemberContent> MemberContent { get; set; }
    }
}
