namespace Micro.Service.Message
{
    public class Event : Message
    {
        public string BrandCode { get; set; }
        public string ReferenceId { get; set; }
        public string ExchangeName { get; set; }
        public string RoutingKey { get; set; }
    }
}
