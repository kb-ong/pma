using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraListRequest
    {
        public int? MessageID { get; set; }
        public int? DocumentTypeID { get; set; }
        public int? MessageTypeID { get; set; }
        public int? MessageStatusID { get; set; }
        public int? MessageTypeOptionID { get; set; }
        public int? DeliveryStateID { get; set; }
        public DateTime? UpdatedDateFrom { get; set; }
        public DateTime? UpdatedDateTo { get; set; }
        public DateTime? CreationDateFrom { get; set; }
        public DateTime? CreationDateTo { get; set; }
        public int? PageSize { get; set; }
        public int? PageIndex { get; set; }
        public string MemberCode { get; set; }
        public string Title { get; set; }
        public int? LanguageCode { get; set; }
        public int? CreationChannelID{ get; set; }
        public int IsAscending { get; set; }
    }

}