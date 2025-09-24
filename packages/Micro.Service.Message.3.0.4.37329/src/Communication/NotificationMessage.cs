using Micro.Service.Message.Promotion;

namespace Micro.Service.Message.Communication
{
	public class NotificationMessage : GenericMessage { }

	public class CampaignNotificationMessage : GenericMessage
	{
		public string Url { get; set; }

        public string Title { get; set; }
	}

	public class PromotionNotificationMessage : GenericMessage
	{
		public string Url { get; set; }

		public PromotionStatusUpdate PromotionMsg { get; set; }
	}
}
