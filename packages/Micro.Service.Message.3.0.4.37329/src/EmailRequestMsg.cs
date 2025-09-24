using System;

namespace Micro.Service.Message
{
	public class EmailRequestMsg
    {
		public string BuCode { get; set;}
		public string Sender { get; set; }
		public string SenderName { get; set; }
		public string Recipient { get; set; }
		public string BccRecipient { get; set; }
		public string CcRecipient { get; set; }
		public string Content { get; set; }
		public DateTime RequestedDate { get; set; }
		public string RequestedBy { get; set; }
		public string Subject { get; set; }
	}
}
