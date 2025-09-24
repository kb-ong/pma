namespace Micro.Service.Message.ProductMaintenance
{
    public class GameMaintenanceMessage : GenericMaintenanceMessage
    {
        public string PlatformGroups { get; set; }
        public bool IsDemoIncluded { get; set; }
    }
}
