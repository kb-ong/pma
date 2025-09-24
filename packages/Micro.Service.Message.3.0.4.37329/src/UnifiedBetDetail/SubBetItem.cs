using System;

namespace Micro.Service.Message.UnifiedBetDetail
{
    public class SubBetItem
    {
        public long ID { get; set; }
        public long MemberBetDetailID { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
