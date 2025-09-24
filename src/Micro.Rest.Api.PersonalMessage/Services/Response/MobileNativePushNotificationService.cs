using System;
using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Services.Response
{
    [Serializable]
    public class MobileNativePushNotificationResponse : ServiceResponseBase
    {
        public bool IsSuccess { get; set; }
        public int ErrorCode { get; set; }
        public string Desc { get; set; }
        public List<dynamic> Response { get; set; }
    }
}