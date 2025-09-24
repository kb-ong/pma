using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class InboxMessagesResponse : ExceptionResponse
    {

        public List<InboxMessagesListItem> InboxMessagesListItem{ get; set; }
        public int TotalUnreadCount { get; set; }
        public int TotalGrandRecordCount { get; set; }
        public TotalUnreadCountClassificationPersonalMessage TotalUnreadCountClassification { get; set; }
    }
}
