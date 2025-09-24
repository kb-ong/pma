using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PromotionDescription
    {
        public int PromotionID { get; set; }
        public string Name { get; set; }
        public DateTime? PromotionStartDate { get; set; }
        public DateTime? PromotionEndDate { get; set; }
        public List<PromotionContent> Content { get; set; }
    }
}