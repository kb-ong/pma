using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IPushNotification
    {
        void PMA_SendingCallWithID(int id, string brandCode, string _request, bool isAnnouncement, Hangfire.Server.PerformContext context, string thirdParty, string traceId = null);
    }
}