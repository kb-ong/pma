using System;
using System.Collections.Generic;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Newtonsoft.Json;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message Template
    ///</Summary>
    public class PersonalMessageTemplateRequest: iPersonalMessageFilter
    {
        /// <summary>
        ///  Gets or sets the Template ID of the <see cref="PersonalMessageTemplate"/> 
        /// </summary>
        public int? TemplateID { get; set; }
        /// <summary>
        ///  Gets or sets the Template Type ID of the <see cref="PersonalMessageTemplate"/> 
        /// </summary>
        public int? TemplateTypeID { get; set; }

        /// <summary>
        ///  Gets or sets the Template Type Option ID of the <see cref="PersonalMessageTemplate"/> 
        /// </summary>
        public int? TemplateTypeOptionID { get; set; }

        /// <summary>
        ///  Gets or sets the Updated Date Range From of  <see cref="PersonalMessageTemplate"/> 
        /// </summary>

        public DateTime? UpdatedDateFrom { get; set; }
        /// /// <summary>
        ///  Gets or sets the Updated Date of  <see cref="PersonalMessageTemplate"/> 
        /// </summary>
        public DateTime? UpdatedDateTo { get; set; }
        
        /// <summary>
        ///  Gets or sets number of records per page. Default to All if no value is passed.  <see cref="PersonalMessageTemplate"/> 
        /// </summary>

        public int? PageSize { get; set; }
        /// <summary>
        ///  Gets or sets the current active page. Default to All if no value is passed.   <see cref="PersonalMessageTemplate"/> 
        /// </summary>
        public int? PageIndex { get; set; }

        [JsonIgnore]
        public int? UsedTemplateID { get; set; }
        [JsonIgnore]
        public int? MessageTypeID { get; set; }
        [JsonIgnore]
        public int? MessageID { get; set; }
        [JsonIgnore]
        public List<string> MemberCode { get; set; }
        [JsonIgnore]
        public int? MessageStatusID { get; set; }
        [JsonIgnore]
        public int? MessageTypeOptionID { get; set; }


        public string Headline { get; set; }
    }

}
