using System;

namespace Micro.Service.Message.ProductMaintenance
{
    public abstract class GenericMaintenanceMessage : Message
    {
        public string BuCode { get; set; }
        public string ProviderName { get; set; }
        public string Currencies { get; set; }
        public bool IsMaintenance { get; set; }
        public bool IsSoftlaunchMaintenance { get; set; }
        public DateTime MaintenanceStartDate { get; set; }
        public DateTime MaintenanceEndDate { get; set; }
        public DateTime? ActualMaintenanceStartDate { get; set; }
        public DateTime? ActualMaintenanceEndDate { get; set; }
        public string Reason { get; set; }
        public string Remarks { get; set; }
        public bool IsScheduled { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedBy { get; set; }
    }
}

