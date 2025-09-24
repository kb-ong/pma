using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PushNotificationResponse
    {
        /// <summary>
        /// Status of server call.
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// Custom message result returned from server.
        /// </summary>
        public string Message { get; set; }
    }
}