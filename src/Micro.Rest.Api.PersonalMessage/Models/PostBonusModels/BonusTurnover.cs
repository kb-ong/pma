using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.Hydra.Models.PostBonusModels
{
    public class BonusTurnover
    {
        public int id { get; set; }
        public string MemberCode { get; set; }
        public decimal BetAmount { get; set; }
        public decimal TurnoverToMeet { get; set; }
        public int BetCount { get; set; }
        public string Status { get; set; }
    }
}