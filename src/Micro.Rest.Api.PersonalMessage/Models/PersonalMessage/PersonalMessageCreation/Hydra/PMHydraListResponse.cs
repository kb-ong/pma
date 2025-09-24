using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraRetrievalListResponse
    {
        public List<HydraMessageListItem> MessageItems { get; set; }
        public int TotalRecords { get; set; }

    }

   
}