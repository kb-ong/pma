namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendAcknowledgementRequest
    {
        public string Brand { get; set; }
        public string SalesforceRefID { get; set; }
        public int PersonalMessageID { get; set; }
        public int PersonalMessageStatusID { get; set; }
        public string ErrorMessage { get; set; }
        public string TimeStamp { get; set; }
    }
}