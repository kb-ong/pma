using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class HydraRequest
    {
        public int MessageId { get; set; }
        public string UserName { get; set; }
    }
}