using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessagesDBResponse
    {
        /// <summary>
        /// List of SendPersonalMessagesRes
        /// </summary>
        public List<SendPersonalMessagesRes> SendPersonalMessagesRes { get; set; }

        /// <summary>
        /// List of PMHydraExternalMessageContentLang
        /// </summary>
        public List<PMHydraExternalMessageContentLang> PMHydraExternalMessageContentLangs { get; set; }
    }
}