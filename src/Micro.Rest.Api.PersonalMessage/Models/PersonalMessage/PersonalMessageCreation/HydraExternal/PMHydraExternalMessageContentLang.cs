using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PMHydraExternalMessageContentLang
    {
        /// <summary>
        /// Id of tblpersonalMessageLang table
        /// </summary>
        public int MessageContentLangId { get; set; }

        /// <summary>
        /// Language id of tblpersonalMessageLang table
        /// </summary>
        public int LanguageId { get; set; }

        /// <summary>
        /// Id of personal message
        /// </summary>
        public int MessageId { get; set; }
    }
}