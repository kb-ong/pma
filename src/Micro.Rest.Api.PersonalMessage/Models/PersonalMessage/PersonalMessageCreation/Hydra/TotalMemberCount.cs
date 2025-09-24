using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.PersonalMessageCreation.Hydra
{
    public class TotalMemberCount
    {
        public int MessageID { get; set; }
        public int English { get; set; } //1 LanguageID
        public int Chinese { get; set; } //2 LanguageID
        public int Vietnam { get; set; } //3 LanguageID
        public int Thailand { get; set; } //4 LanguageID
        public int Indonesian { get; set; } //5 LanguageID
    }
}