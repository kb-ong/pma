using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class Response
    {
        public string Code { get; set; }
        public string Message { get; set; }

        public Response()
        {
            this.Code = "999";
            this.Message = "Testing";
        }
        public Response(string code, string message)
        {
            this.Code = code;
            this.Message = message;
        }
    }
}