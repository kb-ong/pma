using System;
using System.Collections.Generic;

namespace Micro.Service.Message.SiteMaintenance
{
    public class MaintenancePlatformSetting : Message
    {
        public string Platform { get; set; }
        public List<MaintenanceEnvironmentSetting> MaintenanceEnvironmentSettings { get; set; }
    }

    public class MaintenanceEnvironmentSetting
    {
        public DateTimeOffset DatetimeFrom { get; set; }
        public DateTimeOffset DatetimeTo { get; set; }
        public bool IsMaintenance { get; set; }
        public string Environment { get; set; }
    }
}
