using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;

namespace Micro.Service.Core.Base
{
    /// <summary>
    /// Service base clasee
    /// </summary>
    public class ServiceBase
    {        
        public ServiceBase()
        {

        }

        /// <summary>
        /// Handle the unhandled exception
        /// </summary>
        /// <typeparam name="T">The Response object</typeparam>
        /// <param name="ex">The exception</param>
        /// <returns>The response object</returns>
        protected T UnhandledException<T>(Exception ex) where T : ResponseBase, new()
        {
            T response = new T();

            response.ResponseStatus = ResponseStatus.Failed;

            if (response.ResponseMessages == null)
            {
                response.ResponseMessages = new List<Message>();
            }

            response.ResponseMessages.Add(new Message
            {
                MessageType = MessageType.Error,
                MessageDescription = ex.InnerException != null ? ex.InnerException.Message : ex.Message
            });

            // NLog
            Logger logger = LogManager.GetCurrentClassLogger();
            logger.Error(ex);

            return response;
        }
    }
}
