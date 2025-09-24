using System;
using System.ComponentModel.DataAnnotations;

namespace Micro.Service.Message.SiteMaintenance
{
    public class SiteMaintenanceMessage : Message
    {
        public DateTimeOffset DatetimeFrom { get; set; }
        public DateTimeOffset DatetimeTo { get; set; }
        [Required]
        public bool Maintenance { get; set; }
        public string Platform { get; set; }
        public string EnvironmentKey { get; set; }
    }
}
