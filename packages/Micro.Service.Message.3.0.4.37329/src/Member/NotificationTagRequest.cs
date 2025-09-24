namespace Micro.Service.Message.Member
{
    public class NotificationTagRequest: Message
    {
        public string Topics { get; set; }
        public string PushNotificationPlatform { get; set; }
        public string DeviceToken { get; set; }
        public string PackageName { get; set; }
        public string Imei { get; set; }
        public string MacAddress { get; set; }
        public string Membercode { get; set; }
        public string SerialNumber { get; set; }
        public string Os { get; set; }
        public bool IsSuccess { get; set; }
        public string IndividualTopics { get; set; }
        public int AppPackageId { get; set; }
    }
}