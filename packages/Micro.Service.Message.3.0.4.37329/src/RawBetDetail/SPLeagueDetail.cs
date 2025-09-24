using System;
namespace Micro.Service.Message.RawBetDetail
{
    public class SPLeagueDetail : Event
    {
        public string ENName { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
