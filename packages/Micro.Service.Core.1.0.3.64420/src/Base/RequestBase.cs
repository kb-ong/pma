using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Base
{
    /// <summary>
    /// Request base class
    /// </summary>
    public class RequestBase
    {
        private DateTime _requestedDate;

        /// <summary>
        /// Gets or sets Service's function request by, the identity id who send a service request
        /// </summary>
        /// <value>
        /// Request by
        /// </value>
        public string RequestedBy { get; set; }

        /// <summary>
        /// Gets or sets Service's function request date, the date when the service is requested
        /// </summary>
        /// <value>
        /// Request date
        /// </value>
        public DateTime RequestedDate
        {
            get
            {
                if (_requestedDate == null || _requestedDate == DateTime.MinValue)
                {
                    return DateTime.Now;
                }

                return _requestedDate;
            }

            set
            {
                _requestedDate = value;
            }
        }

        /// <summary>
        /// Gets or sets Language Code
        /// </summary>
        /// <value>
        /// Language Code
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the country code
        /// </summary>
        /// <value>
        /// Country Code
        /// </value>
        public string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the currency code
        /// </summary>
        /// <value>
        /// Currency Code
        /// </value>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or sets Paging Info
        /// </summary>
        /// <value>
        /// Paging Info
        /// </value>
        public Page PagingInfo { get; set; }
    }
}
