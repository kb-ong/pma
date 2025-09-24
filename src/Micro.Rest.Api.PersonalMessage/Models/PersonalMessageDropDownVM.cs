using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageDropDownVM
    {
        public List<Message_Status> messageStatus { get; set; }
        public List<NewsApplicableSite> applicableSites { get; set; }
        public List<MessageTypeOption> messageTypeOptions { get; set; }
        public List<MessageDeliveryState> messageDeliveryStates { get; set; }
        public List<PushNotificationSite> pushNotificationSites { get; set; }
    }
    public class Message_Status
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class NewsApplicableSite
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class PushNotificationSite
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class MessageTypeOption
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class MessageDeliveryState
    {
        public int id { get; set; }
        public string name { get; set; }      
    }

}