namespace Micro.Service.Message.Promotion
{
	public class ApplyPromotion: Message
    {
        public string BuCode { get; set; }
        public long CampaignPromotionId { get; set; }
        public string memberCode { get; set; }
    }
}
