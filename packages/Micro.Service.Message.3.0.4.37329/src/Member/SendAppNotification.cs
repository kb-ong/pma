namespace Micro.Service.Message.Member
{
    public class SendAppNotification: Message
    {
        public NotificationType NotificationType { get; set; }
        public string Title { get; set; }
        public string Language { get; set; }
        public int ApplicationType { get; set; }
        public string Message { get; set; }
        public int Category { get; set; }
        public string Action { get; set; }
        public string Url { get; set; }
        public int BadgeCount { get; set; }
        public string MemberCode { get; set; }
        public string[] MemberList { get; set; }
        public string RefreshEvent { get; set; }
    }

    public enum NotificationType
    {
        All,
        Individual,
        Channel,
        Batch,
        Silent_All,
        Silent_Individual
    }
}