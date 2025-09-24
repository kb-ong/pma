using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message Transaction Class for Serialization to be saved in MessageJSON in transaction table
    ///</Summary>
    public class PersonalMessageTransactionClass
    {
        public PersonalMessageSingle PersonalMessage { get; set; }
        public List<PersonalMessageLangSingle> PersonalMessageLang { get; set; }
        public List<PersonalMessagePreDefinedMemberSingle> PersonalMessagePreDefinedMember { get; set; }
    }
}
