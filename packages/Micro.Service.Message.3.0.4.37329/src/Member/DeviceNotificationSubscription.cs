namespace Micro.Service.Message.Member
{
    public class DeviceNotificationSubscription: Message
    {
        public string Os { get; set; }
        public string OsVersionCode { get; set; }
        public string OsVersionNumber { get; set; }
        public string DeviceModel { get; set; }
        public string SerialNumber { get; set; }
        public string DeviceManufacturer { get; set; }
        public string PushNotificationPlatform { get; set; }
        public string DeviceToken { get; set; }
        public string Imei { get; set; }
        public string MacAddress { get; set; }
        public string MemberCode { get; set; }
        public string PackageName { get; set; }
        public string IndividualTopics { get; set; }
    }
}