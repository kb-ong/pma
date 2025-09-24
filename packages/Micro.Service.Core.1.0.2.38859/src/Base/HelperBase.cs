using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Base
{
    /// <summary>
    /// This act as the base class for all REST API helpers.
    /// It provide common functionalities that can be used by 
    /// all sub classes
    /// </summary>
    public class HelperBase
    {
        /// <summary>
        /// Function to handle failed response from service layer
        /// </summary>
        /// <typeparam name="T">Response type</typeparam>
        /// <param name="response">Response object</param>
        protected void HandleFailedResponse<T>(T response) where T : ResponseBase, new()
        {
            if (response.ResponseStatus == ResponseStatus.Failed)
            {
                string errorMessages = string.Empty;
                foreach (var message in response.ResponseMessages)
                {
                    if (string.IsNullOrEmpty(errorMessages))
                    {
                        errorMessages = message.MessageDescription;
                    }
                    else
                    {
                        errorMessages += System.Environment.NewLine + message.MessageDescription;
                    }
                }

                string service = response.GetType().Namespace;
                service = service.Replace(".Responses", string.Empty);

                throw new MicroServiceException(errorMessages, service);
            }
        }
    }
}
