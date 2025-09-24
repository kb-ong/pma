using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraMessageContentLang
    {
        /// <summary>
        /// Id of tblpersonalMessageLang table
        /// </summary>
        public int MessageContentLangId { get; set; }

        /// <summary>
        /// Language id of tblpersonalMessageLang table
        /// </summary>
        public int LanguageId { get; set; }
    }
}