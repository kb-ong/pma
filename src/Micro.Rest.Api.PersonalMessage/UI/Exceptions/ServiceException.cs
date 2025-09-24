using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.UI.Exceptions
{
    public class ServiceException : Exception, IServiceException
    {
        // List of Exception Key
        public static readonly KeyValuePair<string, string> UNKNOWN_SERVICE_EXCEPTION =
            new KeyValuePair<string, string>("SE-0001", "Unknown Service Exception");
        public static readonly KeyValuePair<string, string> SERVICE_CALLING_EXCEPTION =
            new KeyValuePair<string, string>("SE-0002", "Service Calling Exception");

        // Current Exception Key
        protected KeyValuePair<string, string> CurrentExceptionKey;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceException" /> class.
        /// </summary>
        protected ServiceException()
        {
            CurrentExceptionKey = UNKNOWN_SERVICE_EXCEPTION;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceException" /> class.
        /// </summary>
        /// <param name="key">The key.</param>
        public ServiceException(KeyValuePair<string, string> key) : base(key.Value)
        {
            CurrentExceptionKey = key;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceException" /> class.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="innerException">The inner exception.</param>
        public ServiceException(KeyValuePair<string, string> key, Exception innerException)
            : base(key.Value, innerException)
        {
            CurrentExceptionKey = key;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceException" /> class.
        /// </summary>
        /// <param name="errorCode">The error code.</param>
        /// <param name="errorMessage">The error message.</param>
        public ServiceException(string errorCode, string errorMessage)
            : base(string.Format(@"[{0}] {1}", errorCode, errorMessage))
        {
            var key = new KeyValuePair<string, string>(errorCode, errorMessage);
            CurrentExceptionKey = key;
        }


        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceException" /> class.
        /// </summary>
        /// <param name="errorCode">The error code.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="innerException">The inner exception.</param>
        public ServiceException(string errorCode, string errorMessage, Exception innerException)
            : base(string.Format(@"[{0}] {1}", errorCode, errorMessage), innerException)
        {
            var key = new KeyValuePair<string, string>(errorCode, errorMessage);
            CurrentExceptionKey = key;
        }

        /// <summary>
        ///     Gets the error code.
        /// </summary>
        /// <value>
        ///     The error code.
        /// </value>
        public string ErrorCode
        {
            get { return CurrentExceptionKey.Key; }
        }

        /// <summary>
        ///     Gets the error message.
        /// </summary>
        /// <value>
        ///     The error message.
        /// </value>
        public string ErrorMessage
        {
            get { return CurrentExceptionKey.Value; }
        }
    }
}