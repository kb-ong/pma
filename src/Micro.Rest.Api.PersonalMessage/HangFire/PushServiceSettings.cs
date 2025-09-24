using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.HangFire
{
    public class PushServiceSettings
    {
        public PushServiceSettings()
        {
        }

        public PushServiceSettings(string _brand)
        {
            var settings = System.Configuration.ConfigurationManager.AppSettings;
            SkyNetLanguageCodes = settings["SkyNetLanguageCodes"].ToString().Split(',');
            SkyNetPushServiceURL = settings["SkyNetPushServiceURL"].ToString().Replace("{@brandCode}", _brand);
            SkyNetKey = settings["SkyNetKey"].ToString();
            IsBroadcastForPersonalMessageAnnouncement = bool.Parse(settings["IsBroadcastForPersonalMessageAnnouncement"].ToString());
        }
        /// <summary>
        /// Valid Language Codes
        /// </summary>
        public string[] SkyNetLanguageCodes;

        /// <summary>
        /// Push Service URL
        /// </summary>
        public string SkyNetPushServiceURL;

        /// <summary>
        /// Push Service Key
        /// </summary>
        public string SkyNetKey;
        /// <summary>
        /// <summary>
        /// Determines whether to push the personal message
        /// </summary>
        public bool IsBroadcastForPersonalMessageAnnouncement;
    }
}