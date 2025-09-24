using System;

namespace Micro.Service.Message.Communication
{
	public class EmailMessage : GenericMessage
	{
		public string Token { get; set; }
		public string Sender { get; set; }
		public string SenderName { get; set; }
		public string Recipient { get; set; }
		public string BccRecipient { get; set; }
		public string CcRecipient { get; set; }
		public string Subject { get; set; }
		public int? ProviderId { get; set; }
        public int? PoolId { get; set; }
	}
}
