using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraHistoryResponse
    {
        public int MessageID { get; set; }
        public string Title { get; set; }
        public string MessageTypeOptionID { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}