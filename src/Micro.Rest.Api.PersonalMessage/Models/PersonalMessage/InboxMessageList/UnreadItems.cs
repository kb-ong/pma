using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message / Announcement
    ///</Summary>
    public class UnreadItems
    {
        public List<int> MessageId { get; set; }
        public int OldMessageCount { get; set; }
    }
}
