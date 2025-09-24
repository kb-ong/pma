using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PushNotificationRequest
    {
        public string Language { get; set; }
        public string Message { get; set; }
        public string ApplicableSite { get; set; }
        public List<string> Usernames { get; set; }
    }
}