using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class SPTeamDetail : Event
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string LanguageId { get; set; }
        public int SportId { get; set; }
        public int RefBetTypeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
