using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PromotionItem
    {
        public int PromotionID { get; set; }
        public string Name { get; set; }
        public DateTime? PromotionStartDate { get; set; }
        public DateTime? PromotionEndDate { get; set; }
        public string PromoDetail { get; set; }
        public object Content { get; set; }
    }
}