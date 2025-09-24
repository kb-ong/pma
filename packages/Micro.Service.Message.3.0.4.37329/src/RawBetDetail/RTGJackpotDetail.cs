using System;

namespace Micro.Service.Message.RawBetDetail
{
    public class RTGJackpotDetail: Event
    {
        public decimal JackpotAmount { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
