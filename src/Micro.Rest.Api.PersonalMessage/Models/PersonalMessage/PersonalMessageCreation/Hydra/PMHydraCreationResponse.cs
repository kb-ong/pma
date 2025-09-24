using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraCreationResponse : ExceptionResponse
    {
        /// <summary>
        /// Return message id
        /// </summary>
        public int MessageId { get; set; }

        /// <summary>
        /// Return List of MessageContentLang records
        /// </summary>
        public List<PMHydraMessageContentLang> PMHydraMessageContentLang { get; set; }
    }
}