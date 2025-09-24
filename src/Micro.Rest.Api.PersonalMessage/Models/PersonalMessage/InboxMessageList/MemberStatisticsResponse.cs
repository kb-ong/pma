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
    public class MemberStatisticsResponse : ExceptionResponse
    {
        public bool IsSuccess { get; set; }
        public object Statistics { get; set; }
    }
}
