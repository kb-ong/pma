using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageTransactionDetailsResponse
    {
        /// <summary>
        /// Personal Message Item
        /// </summary>
        public PersonalMessageTransaction PersonalMessageTransaction { get; set; }

        /// <summary>
        ///  List of predefine member
        /// </summary>
        public List<PersonalMessagePreDefinedMemberSingle> PersonalMessagePreDefinedMember { get; set; }

        /// <summary>
        ///  list of Message Content Lang
        /// </summary>
        public List<HydraMessageContentLang> MessageContentLang { get; set; }
    }
}