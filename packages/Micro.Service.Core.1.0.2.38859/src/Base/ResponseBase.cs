using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Base
{
    /// <summary>
    /// Response base class
    /// </summary>
    public class ResponseBase
    {
        /// <summary>
        /// Gets or sets the response status. Successful = 1, Failed = 0
        /// </summary>
        /// <value>
        /// Response Status
        /// </value>
        public ResponseStatus ResponseStatus { get; set; }

        /// <summary>
        /// Gets or sets the response messages
        /// </summary>
        /// <value>
        /// Response Messages
        /// </value>
        public List<Message> ResponseMessages { get; set; }

        /// <summary>
        /// Gets or sets the paging info
        /// </summary>
        /// <value>
        /// Paging Info
        /// </value>
        public Page PagingInfo { get; set; }
    }
}
