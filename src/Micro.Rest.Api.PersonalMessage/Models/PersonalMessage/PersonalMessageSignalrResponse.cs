using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageSignalrResponse
    {
        public string ResponseString { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string ExpectionMessage { get; set; }
    }
}