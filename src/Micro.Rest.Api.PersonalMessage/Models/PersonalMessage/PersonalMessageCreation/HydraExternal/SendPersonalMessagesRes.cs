namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessagesRes : ExceptionResponse
    {
        public string SalesforceRefID { get; set; }
        public int PersonalMessageID { get; set; }
        public int PersonalMessageStatusID { get; set; }
        public bool Result { get; set; }
        public int LanguageId { get; set; }
    }
}