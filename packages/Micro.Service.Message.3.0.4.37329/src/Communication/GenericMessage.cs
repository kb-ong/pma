using System;

namespace Micro.Service.Message.Communication
{
	public abstract class GenericMessage : Message
	{
		public string BuCode { get; set; }
		public string CurrencyCode { get; set; }
		public string ReferenceId { get; set; }
		public int? ModuleId { get; set; }
		public long MessageId { get; set; }
		public int? TemplateId { get; set; }
		public string Content { get; set; }
		public string MemberCode { get; set; }
		public string RequestedBy { get; set; }
		public DateTime RequestedDateTime { get; set; }
	}
}
