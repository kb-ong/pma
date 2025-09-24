using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using Micro.Rest.Api.PersonalMessage.Services.Response;
using Micro.Rest.Api.PersonalMessage.UI.Exceptions;
using Micro.Rest.Api.PersonalMessage.UI.Models.Request;
using Micro.Rest.Api.PersonalMessage.UI.Services.Parser;
using NLog;
using RestSharp;
using RestSharp.Deserializers;

namespace Micro.Rest.Api.PersonalMessage.UI.Services.Consumer
{
    public class ServiceClient<TRequest, TResponse> : IServiceClient<TRequest, TResponse>, IDisposable
     where TRequest : ServiceRequestBase
     where TResponse : ServiceResponseBase, new()
    {
        protected static Logger LOGGER = LogManager.GetCurrentClassLogger();
        public string ServiceURL { get; set; }

        protected int Timeout;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceClient{TRequest, TResponse}" /> class.
        /// </summary>
        /// <param name="serviceName">Name of the service.</param>
        /// <exception cref="ServiceConfigurationException"></exception>
        /// <exception cref="ServiceDisabledException"></exception>
        public ServiceClient(string serviceName)
        {
            ServiceURL = !string.IsNullOrEmpty(serviceName) ? serviceName : ConfigurationManager.AppSettings["MobileNativePushNotificationAPI"].ToString();
        }

        public void Dispose()
        {
            // NOOP
        }

        /// <summary>
        ///     Calls the service.
        /// </summary>
        /// <param name="requestObject">The request object.</param>
        /// <param name="contentType">Type of the content.</param>
        /// <param name="url">The URL.</param>
        /// <param name="headers">The headers.</param>
        /// <param name="serializer">The serializer.</param>
        /// <returns></returns>
        /// <exception cref="ServiceException"></exception>
        public virtual TResponse CallService(TRequest requestObject, DataFormat contentType = DataFormat.Json,
            string url = null,
            WebHeaderCollection headers = null, JsonNetSerializer serializer = null)
        {
            var restClient = new RestClient(url ?? this.ServiceURL);
            var restRequest = new RestRequest(requestObject.HttpMethod) { RequestFormat = contentType };

            if (headers != null && headers.Count > 0)
            {
                for (int i = 0; i < headers.Count; i++)
                {
                    restRequest.AddHeader(headers.GetKey(i), headers.Get(i));
                }
            }

            // By default RestSharp can handle xml and json, 
            // but because some of our API server return text/plain
            // so we treat text response as json
            restClient.AddHandler("text/plain", new JsonDeserializer());

            // Use custom JsonSerializer (JsonNetSerializer)
            // Because we need to deal with DateFormatHandling.MicrosoftDateFormat
            restRequest.JsonSerializer = serializer ?? new JsonNetSerializer();

            // Set Timeout (from UIConfigSection.config registry)
            restClient.Timeout = Timeout;

            // No need to serialize since RestClient know how to deal with object serialization
            restRequest.AddBody(requestObject);

            if (requestObject.DeserializeResponse)
            {
                var traceId = Guid.NewGuid().ToString().Substring(24);
                LOGGER.Trace(string.Format("Service Calling ExecuteBegin TraceId: {0} BaseUrl: {1} Timeout: {2}\n  restClient: {3}\n  requestObject: {4}", traceId, restClient.BaseUrl, restClient.Timeout, ConvertToJSON(restClient), ConvertToJSON(requestObject)));
                IRestResponse<TResponse> response = restClient.Execute<TResponse>(restRequest);
                LOGGER.Trace(string.Format("Service Calling ExecuteEnd TraceId: {0} BaseUrl: {1} \n  response.Content: {2}", traceId, restClient.BaseUrl, ConvertToJSON(response.Content)));

                if (response.ErrorMessage != null)  // show connection errors
                {
                    LOGGER.Error(string.Format("Service Calling Warning: {0} Uri: {1} Url: {2}", response.ErrorMessage, response.ResponseUri, url));
                }

                if (response.ErrorException != null)
                {
                    LOGGER.Error(string.Format("Service Calling Error: {0}", response.ErrorException));
                    throw new ServiceException(ServiceException.SERVICE_CALLING_EXCEPTION, response.ErrorException);
                }

                if (response.Data != null)
                {
                    var serviceResponse = (ServiceResponseBase)response.Data;
                }

                return response.Data;
            }
            else
            {
                var response = restClient.Execute(restRequest);
                //LOGGER.Info("Service Calling : {0} | Request : {1} | Response : {2}", serviceUrl, bodyValue, response.Content);

                if (response.ErrorException != null)
                {
                    LOGGER.Error("Service Calling Error: {0}", response.ErrorException);
                    //throw new ServiceException(ServiceException.ServiceCallingException, response.ErrorException);
                }

                string responseValue = response.Content;

                return new TResponse
                {
                    Success = true,
                    RawResponse = responseValue
                };
            }
        }

        private string ConvertToJSON(object obj)
        {
            try
            {
                return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj);
            }
            catch (Exception ex)
            {
                return string.Format("ConvertToJSON exception: {0}", ex);
            }
        }
    }
}