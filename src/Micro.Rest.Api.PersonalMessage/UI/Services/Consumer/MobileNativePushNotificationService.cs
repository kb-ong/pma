using System.Net;
using Micro.Rest.Api.PersonalMessage.Services.Request;
using Micro.Rest.Api.PersonalMessage.Services.Response;
using RestSharp;

namespace Micro.Rest.Api.PersonalMessage.UI.Services.Consumer
{
    /// <summary>
    ///     Summary description for SmsServiceClient
    /// </summary>
    public class MobileNativePushNotificationService : ServiceClient<MobileNativePushNotificationRequest, MobileNativePushNotificationResponse>
    {

        /// <summary>
        ///     Initializes a new instance of the <see cref="MobileNativePushNotificationService" /> class.
        /// </summary>
        public MobileNativePushNotificationService()
            : base("")
        {
        }

        /// <summary>
        /// Call Api to send notification to Mobile App
        /// </summary>
        /// <param name="code">Affiliate Code</param>
        /// <returns></returns>
        public MobileNativePushNotificationResponse PushNativeNotification(string memberCode, string message, int applicationType, string urlRedirection, int category, string language, bool ispma, string messagecontent)
        {
            var header = new WebHeaderCollection
            {
                {"Culture", language}
            };

            if (ispma)
            {
                return CallService(new MobileNativePushNotificationRequest
                {
                    Title = message,
                    Message = messagecontent,
                    Action = "Announcement",
                    Url = urlRedirection,
                    MemberCode = memberCode,
                    NotificationType = string.IsNullOrEmpty(memberCode) ? "All" : "Individual",
                    ApplicationType = applicationType,
                    Language = language,
                    Category = category,
                    IsPMA = ispma
                }, DataFormat.Json, this.ServiceURL, header);
            }
            else
            {
                return CallService(new MobileNativePushNotificationRequest
                {
                    Title = string.Empty,
                    Message = message,
                    Action = "Announcement",
                    Url = urlRedirection,
                    MemberCode = memberCode,
                    NotificationType = string.IsNullOrEmpty(memberCode) ? "All" : "Individual",
                    ApplicationType = applicationType,
                    Language = language,
                    Category = category,
                    IsPMA = ispma
                }, DataFormat.Json, this.ServiceURL, header);
            }
        }
    }
}