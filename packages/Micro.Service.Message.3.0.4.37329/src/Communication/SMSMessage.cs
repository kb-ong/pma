namespace Micro.Service.Message.Communication
{
    public class SMSMessage : GenericMessage
	{
		public string Token { get; set; }
		public long MSISDN { get; set; }
		public int? ProviderId { get; set; }
	}
}
