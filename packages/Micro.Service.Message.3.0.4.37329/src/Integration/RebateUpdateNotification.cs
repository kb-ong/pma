using System;

namespace Micro.Service.Message.Integration
{
    public class RebateUpdateNotification
    {
        public long RebateID { get; set; }
        public string RebateName { get; set; }
        public string RebateProduct { get; set; }
        public int FundInAccount { get; set; }
        public int RebateCategory { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime DateApplied { get; set; }
        public decimal ValidTurnover { get; set; }
        public decimal? RebateAmount { get; set; }
        public int RebateStatus { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Remark { get; set; }
    }
}
