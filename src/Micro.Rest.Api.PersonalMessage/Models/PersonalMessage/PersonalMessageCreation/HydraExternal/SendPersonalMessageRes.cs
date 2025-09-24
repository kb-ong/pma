using Newtonsoft.Json;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessagesRes
    {
        public string SalesforceRefID { get; set; }
        public int PersonalMessageID { get; set; }
        public int PersonalMessageStatusID { get; set; }
        public bool Result { get; set; }
    }
}
