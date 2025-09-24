using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraUpdateResponse : ExceptionResponse
    {
        /// <summary>
        /// Return true when successful
        /// </summary>
        public bool Result { get; set; }

        /// <summary>
        /// Return List of MessageContentLang records
        /// </summary>
        public List<PMHydraMessageContentLang> PMHydraMessageContentLang { get; set; }
    }
}