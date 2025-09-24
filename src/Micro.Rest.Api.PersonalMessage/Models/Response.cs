using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class ExceptionResponse
    {
        public string ErrorMessage { get; set; }

        public ExceptionResponse()
        {
            this.ErrorMessage = string.Empty;
        }
        public ExceptionResponse(string _errormessage)
        {
            this.ErrorMessage = _errormessage;
        }
    }
}