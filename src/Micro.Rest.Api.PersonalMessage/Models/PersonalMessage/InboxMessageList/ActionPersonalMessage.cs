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
    public class ActionPersonalMessage
    {
        /// <summary>
        /// Gets or sets ID.
        /// </summary>
        public int? Id { get; set; }
        /// <summary>
        /// Gets or sets URL.
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// Gets or sets RequireLogin.
        /// </summary>
        public bool? RequireLogin { get; set; }
        /// <summary>
        /// Gets or sets Label.
        /// </summary>
        public string Label { get; set; }
    }

}
